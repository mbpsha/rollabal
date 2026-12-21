using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingObject1 : MonoBehaviour
{
    public GameObject Setting;

    private bool movingRight = true;
    private float moveSpeed = 2f;
    private float minZ = -3f;
    private float maxZ = 3f;

    void Start()
    {
        // Tetap ambil di Start untuk default, tapi update di Update agar real-time
        if (Setting != null && Setting.GetComponent<SettingController>() != null)
        {
            var config = Setting.GetComponent<SettingController>();
            moveSpeed = config.movingObjectSpeed;
            minZ = config.minZ;
            maxZ = config.maxZ;
        }
    }

    void Update()
    {
        // Ambil nilai dari SettingController setiap frame supaya bisa berubah real-time
        if (Setting != null && Setting.GetComponent<SettingController>() != null)
        {
            var config = Setting.GetComponent<SettingController>();
            moveSpeed = config.movingObjectSpeed;
            minZ = config.minZ;
            maxZ = config.maxZ;
        }

        float step = moveSpeed * Time.deltaTime;
        Vector3 pos = transform.position;

        if (movingRight)
        {
            pos.z += step;
            if (pos.z >= maxZ)
            {
                pos.z = maxZ;
                movingRight = false;
            }
        }
        else
        {
            pos.z -= step;
            if (pos.z <= minZ)
            {
                pos.z = minZ;
                movingRight = true;
            }
        }

        transform.position = pos;
    }
}
