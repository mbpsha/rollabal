using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class MenuManager : MonoBehaviour
{
    //public TMP_Text panelName;

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    // Function untuk set skin player
    public void SetPlayerSkin(string skinColor)
    {
        // Simpan pilihan skin ke PlayerPrefs
        PlayerPrefs.SetString("PlayerSkin", skinColor);
        PlayerPrefs.Save();

        Debug.Log("Player skin changed to: " + skinColor);
    }

    // Function untuk tiap button
    public void SetBlueSkin()
    {
        SetPlayerSkin("Blue");
    }

    public void SetGreenSkin()
    {
        SetPlayerSkin("Green");
    }

    public void SetYellowSkin()
    {
        SetPlayerSkin("Yellow");
    }

    public void SetRedSkin()
    {
        SetPlayerSkin("Red");
    }
}
