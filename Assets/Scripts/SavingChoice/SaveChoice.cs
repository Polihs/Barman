using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveChoice : MonoBehaviour
{
    [SerializeField] private GameObject choiceButton;
    [SerializeField] private GameObject Traduttore;

    //se il giocatore ha scelto di seguire il consiglio nella scena 4 allora fai comparire il traduttore
    private void Start()
    {
        string sceltaPrecedente = PlayerPrefs.GetString("SceltaBottone");
        if (Traduttore !=null && sceltaPrecedente == "si")
        {
            Traduttore.SetActive(true);
        }
    }

    private void Update()
    {
       string sceltaPrecedente =  PlayerPrefs.GetString("SceltaBottone");
       if(choiceButton != null)
       {
            if (sceltaPrecedente == "no")
            {
                choiceButton.SetActive(false);
            }
       }
    }
    public void SaveCorrectChoice()
    {
        PlayerPrefs.SetString("SceltaBottone", "si"); //"si" vuol dire che il personaggio a fatto la scelta "giusta"
        PlayerPrefs.Save();
    }
    public void SaveIncorrectChoice()
    {
        PlayerPrefs.SetString("SceltaBottone", "no"); //"no" vuol dire che il personaggio a fatto la scelta "sbagliata"
        PlayerPrefs.Save();
    }
}
