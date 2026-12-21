using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerSetting : MonoBehaviour
{
    // Rigidbody of the player.
    private Rigidbody rb;

    // Variable to keep track of collected "PickUp" objects.
    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Speed at which the player moves.
    //public float speed = 0;
    public GameObject Setting;

    // Jump runtime state (dibaca parameternya dari SettingController)
    private bool isGrounded = false;
    private int jumpCount = 0;

    // Dash runtime state
    private bool canDash = true;
    private float dashCooldownTimer = 0f;

    // Timer runtime state
    private float timeRemaining;
    private bool timerRunning = false;

    // Health runtime state
    private int currentHealth;

    // Invincibility state (untuk invincibility frames setelah kena damage)
    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private Renderer playerRenderer;

    // Game state
    private bool gameEnded = false;

    // Respawn position
    private Vector3 spawnPosition;

    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;

    // UI text component to display timer
    public TextMeshProUGUI timerText;

    // UI text component to display health
    public TextMeshProUGUI healthText;

    // UI object to display winning text.
    public GameObject winTextObject;

    // SFX
    [Header("SFX")]
    public AudioSource sfxSource;       // optional; kalau null akan dibuat otomatis
    public AudioClip jumpClip;
    public AudioClip pickUpItemClip;
    public AudioClip damageClip;        // SFX saat kena damage

    // Player Skins
    [Header("Player Skins")]
    public Material blueSkin;
    public Material greenSkin;
    public Material yellowSkin;
    public Material redSkin;

    // Start is called before the first frame update.
    void Start()
    {
        // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

        // Simpan posisi spawn awal
        spawnPosition = transform.position;

        // Apply skin yang dipilih
        ApplyPlayerSkin();

        // Initialize count to zero.
        count = 0;

        // Update the count display.
        SetCountText();

        // Initially set the win text to be inactive.
        winTextObject.SetActive(false);

        // Siapkan AudioSource untuk SFX
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f; // 2D sound; ubah ke 1f jika mau 3D

        // Initialize timer dari SettingController
        if (Setting != null && Setting.GetComponent<SettingController>() != null)
        {
            timeRemaining = Setting.GetComponent<SettingController>().gameTime;
            timerRunning = true;
            UpdateTimerDisplay();

            // Initialize health
            currentHealth = Setting.GetComponent<SettingController>().playerMaxHealth;
            UpdateHealthDisplay();
        }

        // Get player renderer untuk efek visual invincibility
        playerRenderer = GetComponent<Renderer>();
        if (playerRenderer == null)
        {
            // Coba cari di child objects
            playerRenderer = GetComponentInChildren<Renderer>();
        }
    }

    // Update dipanggil setiap frame untuk membaca input lompat
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TryJump();
        }

        // Dash dengan Shift
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            TryDash();
        }

        // Update dash cooldown timer
        if (!canDash)
        {
            dashCooldownTimer -= Time.deltaTime;
            if (dashCooldownTimer <= 0f)
            {
                canDash = true;
            }
        }

        // Update timer countdown
        if (timerRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay();
            }
            else
            {
                // Waktu habis
                timeRemaining = 0;
                timerRunning = false;
                UpdateTimerDisplay();
                TimeUp();
            }
        }

        // Update invincibility timer
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0f)
            {
                isInvincible = false;
                // Kembalikan tampilan normal
                if (playerRenderer != null)
                {
                    playerRenderer.enabled = true;
                }
            }
            else
            {
                // Efek berkedip saat invincible
                if (playerRenderer != null)
                {
                    playerRenderer.enabled = (Mathf.FloorToInt(invincibilityTimer * 10f) % 2 == 0);
                }
            }
        }
    }

    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Store the X and Y components of the movement.
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // FixedUpdate is called once per fixed frame-rate frame.
    private void FixedUpdate()
    {
        // Ambil arah kamera
        Camera cam = Camera.main;
        Vector3 camForward = cam.transform.forward;
        Vector3 camRight = cam.transform.right;
        camForward.y = 0f; // Biar nggak miring ke atas/bawah
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // Movement relatif ke kamera
        Vector3 moveDir = camForward * movementY + camRight * movementX;

        // Apply force to the Rigidbody to move the player.
        float playerSpeed = Setting.GetComponent<SettingController>().playerSpeed;
        rb.AddForce(moveDir * playerSpeed);
    }

    private void TryJump()
    {
        var config = Setting.GetComponent<SettingController>();
        if (config == null) return;

        // Ambil parameter dari SettingController
        float jumpForce = config.jumpForce;
        int maxJumps = config.maxJumps;

        if (isGrounded || jumpCount < maxJumps - 1)
        {
            // Reset kecepatan vertikal saat akan melompat supaya responsif
            if (rb.velocity.y < 0f)
            {
                rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            }

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            jumpCount++;

            // SFX lompat
            PlaySfx(jumpClip);
        }
    }

    private void TryDash()
    {
        if (!canDash) return;

        var config = Setting.GetComponent<SettingController>();
        if (config == null) return;

        // Ambil arah kamera untuk dash
        Camera cam = Camera.main;
        Vector3 camForward = cam.transform.forward;
        Vector3 camRight = cam.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // Dash ke arah input terakhir (atau forward jika tidak ada input)
        Vector3 dashDirection;
        if (movementX != 0f || movementY != 0f)
        {
            dashDirection = camForward * movementY + camRight * movementX;
            dashDirection.Normalize();
        }
        else
        {
            dashDirection = camForward; // Default dash ke depan
        }

        // Apply dash force
        rb.AddForce(dashDirection * config.dashForce, ForceMode.Impulse);

        // Set cooldown
        canDash = false;
        dashCooldownTimer = config.dashCooldown;
    }


    void OnTriggerEnter(Collider other)
    {
        // Check if the object the player collided with has the "PickUp" tag.
        if (other.gameObject.CompareTag("PickUp"))
        {
            // SFX pick up
            PlaySfx(pickUpItemClip);

            // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);

            // Increment the count of "PickUp" objects collected.
            count = count + 1;

            // Update the count display.
            SetCountText();
        }
    }

    // Helper untuk play SFX
    private void PlaySfx(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip);
    }

    // Function to update the displayed count of "PickUp" objects collected.
    void SetCountText()
    {
        // Update the count text with the current count.
        countText.text = "Count: " + count.ToString();

        // Check if the count has reached or exceeded the win condition.
        if (count >= 12)
        {
            // Display the win text.
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";

            // Stop timer
            timerRunning = false;

            // Destroy the enemy GameObject.
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    // Function to update timer display
    void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
    }

    // Function to update health display
    void UpdateHealthDisplay()
    {
        if (healthText == null) return;

        healthText.text = "Health: " + currentHealth.ToString();
    }

    // Function to take damage
    void TakeDamage(int damage)
    {
        if (gameEnded || isInvincible) return;

        currentHealth -= damage;
        UpdateHealthDisplay();

        // SFX damage
        PlaySfx(damageClip);

        if (currentHealth <= 0)
        {
            // Player mati
            Die();
        }
        else
        {
            // Masih hidup - mulai periode invincibility
            ActivateInvincibility();
        }
    }

    // Function untuk mengaktifkan invincibility frames
    void ActivateInvincibility()
    {
        if (Setting != null)
        {
            SettingController config = Setting.GetComponent<SettingController>();
            if (config != null)
            {
                isInvincible = true;
                invincibilityTimer = config.invincibilityDuration;
                Debug.Log("Invincibility aktif untuk " + invincibilityTimer + " detik");
            }
        }
    }

    // Function dipanggil saat waktu habis
    void TimeUp()
    {
        // Game over - waktu habis
        Die("Time's Up!");
    }

    // Function untuk player mati
    void Die(string reason = "You Lose!")
    {
        if (gameEnded) return; // Prevent multiple calls

        gameEnded = true;

        // Stop timer
        timerRunning = false;

        // Display game over text
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = reason;

        // Destroy player
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Ambil damage dari SettingController
            int damage = 1; // default
            if (Setting != null && Setting.GetComponent<SettingController>() != null)
            {
                damage = Setting.GetComponent<SettingController>().enemyDamage;
            }

            // Kurangi health
            TakeDamage(damage);

            // Jika masih hidup, dorong player menjauh dari enemy (knockback)
            if (currentHealth > 0)
            {
                Vector3 knockbackDirection = (transform.position - collision.transform.position).normalized;
                rb.AddForce(knockbackDirection * 5f, ForceMode.Impulse); // knockback force
            }
        }

    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.collider.isTrigger) return;
        if (collision.gameObject.CompareTag("Enemy")) return;

        foreach (var contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                jumpCount = 0; // reset jatah lompat saat menyentuh tanah
                break;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.isTrigger) return;
        if (collision.gameObject.CompareTag("Enemy")) return;
        isGrounded = false;
    }

    // Function untuk respawn player setelah jatuh ke death zone
    public void FallIntoDeathZone()
    {
        if (gameEnded) return;

        // Kurangi health
        TakeDamage(1);

        // Jika masih hidup, respawn
        if (currentHealth > 0)
        {
            Respawn();
        }
        // Jika health habis, Die() sudah dipanggil dari TakeDamage()
    }

    // Function untuk respawn player ke posisi awal
    private void Respawn()
    {
        // Reset posisi ke spawn point
        transform.position = spawnPosition;

        // Reset velocity
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Reset jump state
        isGrounded = false;
        jumpCount = 0;

        Debug.Log("Player respawned at spawn position");
    }

    // Function untuk apply skin yang dipilih
    private void ApplyPlayerSkin()
    {
        // Ambil skin yang tersimpan dari PlayerPrefs
        string selectedSkin = PlayerPrefs.GetString("PlayerSkin", "Blue"); // Default Blue

        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null)
        {
            renderer = GetComponentInChildren<Renderer>();
        }

        if (renderer != null)
        {
            switch (selectedSkin)
            {
                case "Blue":
                    if (blueSkin != null) renderer.material = blueSkin;
                    break;
                case "Green":
                    if (greenSkin != null) renderer.material = greenSkin;
                    break;
                case "Yellow":
                    if (yellowSkin != null) renderer.material = yellowSkin;
                    break;
                case "Red":
                    if (redSkin != null) renderer.material = redSkin;
                    break;
            }
            Debug.Log("Applied skin: " + selectedSkin);
        }
    }


}