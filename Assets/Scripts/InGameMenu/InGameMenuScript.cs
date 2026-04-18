using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class InGameMenuScript : MonoBehaviour
{

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixer SFMixer;
    [SerializeField] private UnityEngine.UI.Slider slider;
    [SerializeField] private UnityEngine.UI.Slider sliderSFX;
    [SerializeField] private GameObject iconLoading;
    private bool IsMenuOpen = false;
    private bool IsSettingMenuOpen = false;

    private string[] dataToSave = {"","",""};
    [System.Serializable]
    public class Wrapper<T>
    {
        public T[] Items;
    }

    private void Start()
    {
        float volume;
        volume = PlayerPrefs.GetFloat("Volume"); 
        audioMixer.SetFloat("volume", volume);
        slider.value = volume;
        menuPanel.SetActive(false);
        
    }

    public void Riprendi()
    {
        menuPanel.SetActive(false);
        IsMenuOpen = false;
    }

    public void Impostazioni()
    {
        //nascondi panel menu 
        menuPanel.SetActive(false);
        //mostra panel impostazioni
        settingPanel.SetActive(true);
        //cambio i bool per usare il pulsante esc
        IsSettingMenuOpen = true;
        IsMenuOpen = false;

    }
    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("volume", volume);
        PlayerPrefs.SetFloat("Volume", volume); 
    }

    public void SetVolumeSFX(float volumesfx)
    {
        //sfx
        SFMixer.SetFloat("volumeSF", volumesfx);
        PlayerPrefs.SetFloat("VolumeSFX", volumesfx);
    }
    public void Salva()
    {
        //prendo lo slot in cui fare il salvataggio
        int slot = PlayerPrefs.GetInt("SlotScelto");
        // Ottiene il nome della scena corrente
        string currentSceneName = SceneManager.GetActiveScene().name;;
        // Recupera la stringa JSON dai PlayerPrefs.
        string jsonArray = PlayerPrefs.GetString("SavedStringArray");
        // Converte la stringa JSON di nuovo in un array di stringhe utilizzando JsonUtility e il wrapper.
        dataToSave = JsonUtility.FromJson<Wrapper<string>>(jsonArray).Items;
        //salvo nello slot il nuovo scenario
        dataToSave[slot] = currentSceneName;
        // Converte l'array di stringhe in una stringa JSON utilizzando JsonUtility e il wrapper.
        jsonArray = JsonUtility.ToJson(new Wrapper<string> { Items = dataToSave });
        // Salva la stringa JSON nei PlayerPrefs sotto la chiave "SavedStringArray".
        PlayerPrefs.SetString("SavedStringArray", jsonArray);
        PlayerPrefs.Save();
        Debug.Log("Array di stringhe salvato: " + jsonArray);
        StartCoroutine(HideIconLoding());

    }
    IEnumerator HideIconLoding()
    {
        yield return new WaitForSeconds(2f);
        iconLoading.SetActive(false);//lo si mette true tramite il bottone

    }

    public void TornaAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void TornaAlMenuDiGioco()
    {
        //nascondi panel impostazioni
        settingPanel.SetActive(false);
        //mostra panel menu
        menuPanel.SetActive(true);
        //cambio i bool per usare il pulsante esc
        IsSettingMenuOpen = false;
        IsMenuOpen = true;
    }
    private void Update()
    {
       //se il menu è nascosto, attivo il menu con ESC
       if (Input.GetKeyUp(KeyCode.Escape) && !IsMenuOpen)
       {
          menuPanel.SetActive(true);
          IsMenuOpen = true;
       }
       else if (Input.GetKeyUp(KeyCode.Escape) && IsMenuOpen && !IsSettingMenuOpen)
       {
         //se il menu è attivo nascondo il menu con ESC
         menuPanel.SetActive(false);
         IsMenuOpen = false;
       }else if(Input.GetKeyUp(KeyCode.Escape) && !IsMenuOpen && IsSettingMenuOpen)
       {
            //se il menu è attivo nascondo il menu con ESC
            settingPanel.SetActive(false);
            IsSettingMenuOpen = false;
       }
    }
}
