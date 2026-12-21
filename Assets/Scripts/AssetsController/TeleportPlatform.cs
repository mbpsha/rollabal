using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportPlatform : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform destinationPoint; // Titik tujuan teleport
    public float teleportDelay = 0.1f; // Delay sebelum teleport (opsional)

    [Header("Visual Effect (Optional)")]
    public ParticleSystem teleportEffect; // Efek particle saat teleport (opsional)

    private bool canTeleport = true;

    private void OnTriggerEnter(Collider other)
    {
        // Cek jika yang masuk adalah player
        if (other.gameObject.CompareTag("Player") && canTeleport)
        {
            StartCoroutine(TeleportPlayer(other.gameObject));
        }
    }

    private IEnumerator TeleportPlayer(GameObject player)
    {
        canTeleport = false; // Prevent multiple teleports

        // Play effect jika ada
        if (teleportEffect != null)
        {
            teleportEffect.Play();
        }

        // Delay sebelum teleport
        yield return new WaitForSeconds(teleportDelay);

        // Teleport player ke destination
        if (destinationPoint != null)
        {
            player.transform.position = destinationPoint.position;

            // Reset velocity player agar tidak terbawa momentum
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Debug.Log("Player teleported to: " + destinationPoint.name);
        }
        else
        {
            Debug.LogWarning("Destination point not set!");
        }

        // Cooldown sebelum bisa teleport lagi
        yield return new WaitForSeconds(0.5f);
        canTeleport = true;
    }
}
