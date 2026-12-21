using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Cek jika yang masuk adalah player
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerSetting player = other.GetComponent<PlayerSetting>();
            if (player != null)
            {
                // Player jatuh ke death zone
                player.FallIntoDeathZone();
            }
        }
    }
}
