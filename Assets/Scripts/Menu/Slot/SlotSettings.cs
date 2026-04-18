using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SlotSettings : MonoBehaviour
{
    private string[] dataToSave = { "", "", "" };
    private string[] loadedData;
    [SerializeField] private Button[] arrayBottoni;
    [SerializeField] private Button[] arrayBottoniCancella;
    [SerializeField] private TextMeshProUGUI[] text_ScenaSalvata;
    [SerializeField] private Sprite image_SlotSbloccato;
    [SerializeField] private Sprite image_SlotBloccato;
    [SerializeField] private Image[] image_BgSlot;
    [SerializeField] private GameObject popup;
    [SerializeField] private GameObject loadingScreen;

    [System.Serializable]
    public class Wrapper<T>
    {
        public T[] Items;
    }

    

    private void LoadArray()
    {
        if (PlayerPrefs.HasKey("SavedStringArray"))
        {
            string jsonArray = PlayerPrefs.GetString("SavedStringArray");
            loadedData = JsonUtility.FromJson<Wrapper<string>>(jsonArray).Items;
            Debug.Log("Array di stringhe caricato: " + string.Join(", ", loadedData));
        }
        else
        {
            Debug.Log("Nessun array di stringhe salvato trovato!");
        }
    }
    private void Awake()
    {
        //se il playerPrefs non ha la chiave di salvataggio
        if (!PlayerPrefs.HasKey("SavedStringArray"))
        {
            for(int i =0; i<arrayBottoni.Length; i++)
            {
                TextMeshProUGUI text =  arrayBottoni[i].GetComponentInChildren<TextMeshProUGUI>();
                text.text = "New Game";
                image_BgSlot[i].overrideSprite = image_SlotBloccato;
                arrayBottoniCancella[i].enabled = false;
                text_ScenaSalvata[i].text = "";//text Scena salvata vuoto
                /*carico il punto di salvataggio perchè SaveStringArray non esiste*/
                // Converte l'array di stringhe in una stringa JSON utilizzando JsonUtility e il wrapper.
                string jsonArray = JsonUtility.ToJson(new Wrapper<string> { Items = dataToSave });
                // Salva la stringa JSON nei PlayerPrefs sotto la chiave "SavedStringArray".
                PlayerPrefs.SetString("SavedStringArray", jsonArray);
                PlayerPrefs.Save();
            }
        }//se c'è qualche dato o tutti i dati caricati
        if (PlayerPrefs.HasKey("SavedStringArray"))
        {
            LoadArray();
            for (int i = 0; i < loadedData.Length; i++)
            {
                if (loadedData[i] == "")
                {
                    TextMeshProUGUI text = arrayBottoni[i].GetComponentInChildren<TextMeshProUGUI>();
                    text.text = "New Game";
                    image_BgSlot[i].overrideSprite = image_SlotBloccato;
                    text_ScenaSalvata[i].text = "";//non c'è ancora nessuna scena salvata qui
                    arrayBottoniCancella[i].enabled = false;
                }
                else
                {
                    TextMeshProUGUI text = arrayBottoni[i].GetComponentInChildren<TextMeshProUGUI>();
                    text.text = "Play";
                    image_BgSlot[i].overrideSprite = image_SlotSbloccato;
                    /*Prendo la scena e inserisco il nome nella stringa testoScenaSalvata*/
                    text_ScenaSalvata[i].text = loadedData[i].ToString();
                    arrayBottoniCancella[i].enabled = true;//abilito il pulsante cancella salvataggio
                }
            }
        }
    }
    public void Gioca(int slotAttuale)
    {
        // Salva lo slot per il salvataggio nei PlayerPrefs
        PlayerPrefs.SetInt("SlotScelto", slotAttuale);
        PlayerPrefs.Save();//salvo lo slot scelto
        //se lo slot non è vuoto carico la scena salvata
        if (loadedData[slotAttuale] != "")
        {  
            string scenaDaCaricare = loadedData[slotAttuale]; //prendere la scena da caricare dello slot
            StartCoroutine(LoadAsynchronously(scenaDaCaricare));
        }
        else
        {
            //se lo slot è vuoto carico la prima scena
            StartCoroutine(LoadAsynchronously("Prologo"));
        }
    }

    IEnumerator LoadAsynchronously(string sceneName)
    {
        loadingScreen.SetActive(true);
        // Inizia il caricamento asincrono della scena
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        // Assicura che la scena non venga attivata immediatamente
        operation.allowSceneActivation = false;
        while (!operation.isDone)
        {
            // Calcola il progresso: si ferma a 0.9 perché Unity considera la scena caricata al 90%
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Se il caricamento è quasi completato, attiva la scena
            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
            }
            yield return null;
        }
    }

    public void DeleteData(int slotAttuale)
    {
        //se ci sono dati
        if (loadedData[slotAttuale]!= "")
        {
            // Recupera la stringa JSON dai PlayerPrefs.
            string jsonArray = PlayerPrefs.GetString("SavedStringArray");
            // Converte la stringa JSON di nuovo in un array di stringhe utilizzando JsonUtility e il wrapper.
            dataToSave = JsonUtility.FromJson<Wrapper<string>>(jsonArray).Items;
            //Cancello i dati
            dataToSave[slotAttuale] = ""; //per il salvataggio
            loadedData[slotAttuale] = ""; //finchè non cambia scena
            // Converte l'array di stringhe in una stringa JSON utilizzando JsonUtility e il wrapper.
            jsonArray = JsonUtility.ToJson(new Wrapper<string> { Items = dataToSave });
            // Salva la stringa JSON nei PlayerPrefs sotto la chiave "SavedStringArray".
            PlayerPrefs.SetString("SavedStringArray", jsonArray);
            PlayerPrefs.Save();
            //rendo il bottone cancella non più cliccabile
            arrayBottoniCancella[slotAttuale].enabled = false;
            //resetto la scritta del bottone
            TextMeshProUGUI text = arrayBottoni[slotAttuale].GetComponentInChildren<TextMeshProUGUI>();
            text.text = "New Game";
            image_BgSlot[slotAttuale].overrideSprite = image_SlotBloccato;
            //resetto la scritta della scena salvata
            text_ScenaSalvata[slotAttuale].text = "";
            Debug.Log("dati cancellati");
            popup.SetActive(true);
        }
    }

    public void OKbuttonPopup()
    {
        popup.SetActive(false);
    }

    public void TornaAlMenu()
    {
        SceneManager.LoadSceneAsync("Menu");
    }
}
