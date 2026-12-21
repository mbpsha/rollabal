using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraModify : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    // Rotasi kamera
    private float yaw = 0f;
    private float pitch = 20f;
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 80f;
    public float distance = 6f;

    private bool isRotating = false;

    void Start()
    {
        offset = transform.position - player.transform.position;
        // Inisialisasi yaw dan pitch dari offset
        Vector3 dir = offset.normalized;
        distance = offset.magnitude;
        yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        pitch = Mathf.Asin(dir.y) * Mathf.Rad2Deg;
    }

    void LateUpdate()
    {
        // Mouse input
        if (Input.GetMouseButtonDown(1))
            isRotating = true;
        if (Input.GetMouseButtonUp(1))
            isRotating = false;

        if (isRotating)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            yaw += mouseX * mouseSensitivity;
            pitch -= mouseY * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // Hitung posisi kamera berdasarkan yaw & pitch
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 camOffset = rotation * new Vector3(0, 0, -distance);
        transform.position = player.transform.position + camOffset;
        transform.LookAt(player.transform.position);
    }
}