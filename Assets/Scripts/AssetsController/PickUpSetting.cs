using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpSetting : MonoBehaviour
{
    private GameObject Setting;

    private float PickUpXRotation;
    private float PickUpYRotation;
    private float PickUpZRotation;


    void Start()
    {
        Setting = GameObject.FindGameObjectWithTag("Setting");
        PickUpXRotation = Setting.GetComponent<SettingController>().PickUpXRotation;
        PickUpYRotation = Setting.GetComponent<SettingController>().PickUpYRotation;
        PickUpZRotation = Setting.GetComponent<SettingController>().PickUpZRotation;
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate the object on X, Y, and Z axes by specified amounts, adjusted for frame rate.
        transform.Rotate(new Vector3(PickUpXRotation, PickUpYRotation, PickUpZRotation) * Time.deltaTime);
    }

}