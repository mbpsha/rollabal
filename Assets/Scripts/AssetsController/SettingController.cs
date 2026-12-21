using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SettingController : MonoBehaviour
{
    [Header("Player Settings")]
    public float playerSpeed = 10;
    public float enemySpeed = 5;
    public float jumpForce = 7.5f; // Tinggi lompatan (gaya impuls ke atas)
    public int maxJumps = 2;       // 1 = single jump, 2 = double jump
    public int playerMaxHealth = 3; // Jumlah nyawa player (default 3)
    public int enemyDamage = 1;     // Damage yang diberikan enemy per hit
    public float knockbackForce = 5f; // Gaya knockback saat player kena damage
    public float invincibilityDuration = 2f; // Durasi invincibility setelah kena damage (dalam detik)
    public float dashForce = 15f; // Kekuatan dash
    public float dashCooldown = 1f; // Cooldown dash dalam detik

    [Header("Moving Object Settings")]
    public float movingObjectSpeed = 3f; // Kecepatan gerak objek bergerak
    // Range gerak (Z min dan Z max)
    public float minZ = -3f;
    public float maxZ = 3f;

    [Header("Timer Settings")]
    public float gameTime = 60f;   // Waktu game dalam detik (default 60 detik / 1 menit)

    [Header("Pickup Settings")]
    public float PickUpXRotation = 45;
    public float PickUpYRotation = 45;
    public float PickUpZRotation = 55;



    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
