using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AllHomeMenu : MonoBehaviour
{
    [SerializeField] private GameObject panelSetting;
    [SerializeField] private Slider slider;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Button[] bottoniMenu;

    private void Start()
    {
        float volume;
        volume = PlayerPrefs.GetFloat("Volume");
        audioMixer.SetFloat("volume", volume);
        slider.value= volume;

        //disattivo tutti i bottoni per evitare click non voluti
        DisableAllButton();
    }
    /*SettingPanel*/
    public void ShowSettingPanel()
    {
        panelSetting.SetActive(true);
        //disattiva tutti i bottoni quando apri il panel impostazioni
        DisableAllButton();
    }
    public void HideSettingPanel()
    {
        panelSetting.SetActive(false);
        EnableAllButton(); //li riattivo
    }
    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("volume",volume);
        PlayerPrefs.SetFloat("Volume", volume);
    }
    /*Crediti*/
    public void Crediti()
    {
        SceneManager.LoadScene("Crediti");
    }
    /*Quit Button*/
    public void QuitApplication()
    {
        Application.Quit();
    }
    /*Change Scene slot*/
    public void GiocaToSlot()
    {
        SceneManager.LoadScene("Slot");
    }
    /* Abilità bottoni*/
    private void EnableAllButton()
    {
        foreach (Button b in bottoniMenu)
        {
            b.enabled = true;
        }
    }

    private void DisableAllButton()
    {
        foreach (Button b in bottoniMenu)
        {
            b.enabled = false;
        }
    }
}
