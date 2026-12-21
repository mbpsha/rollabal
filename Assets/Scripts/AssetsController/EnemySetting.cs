using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySetting : MonoBehaviour
{
    // Reference to the player's transform.
    public Transform player;

    // Reference to the NavMeshAgent component for pathfinding.
    private NavMeshAgent navMeshAgent;

    // Reference to SettingController GameObject (sama seperti PlayerSetting)
    public GameObject Setting;

    // Start is called before the first frame update.
    void Start()
    {
        // Get and store the NavMeshAgent component attached to this object.
        navMeshAgent = GetComponent<NavMeshAgent>();

        // Set kecepatan enemy dari SettingController (mengikuti pola PlayerSetting)
        if (Setting != null)
        {
            navMeshAgent.speed = Setting.GetComponent<SettingController>().enemySpeed;
        }
        else
        {
            navMeshAgent.speed = 5; // Kecepatan default jika Setting tidak di-assign
            Debug.LogWarning("Setting GameObject tidak di-assign di EnemySetting! Menggunakan kecepatan default.");
        }
    }

    // Update is called once per frame.
    void Update()
    {
        // Update kecepatan enemy dari SettingController setiap frame (seperti PlayerSetting di FixedUpdate)
        if (Setting != null)
        {
            navMeshAgent.speed = Setting.GetComponent<SettingController>().enemySpeed;
        }

        // If there's a reference to the player...
        if (player != null)
        {
            // Set the enemy's destination to the player's current position.
            navMeshAgent.SetDestination(player.position);
        }
    }
}
