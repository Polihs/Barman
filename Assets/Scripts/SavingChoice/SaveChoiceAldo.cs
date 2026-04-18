using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveChoiceAldo : MonoBehaviour
{
    [SerializeField] private GameObject choiceButton;

    private void Update()
    {
        string sceltaPrecedente = PlayerPrefs.GetString("AldoScelta");
        if (choiceButton != null)
        {
            if (sceltaPrecedente == "no")
            {
                choiceButton.SetActive(false);
            }
        }
    }
    public void SaveCorrectChoice()
    {
        PlayerPrefs.SetString("AldoScelta", "si"); //"si" vuol dire che il personaggio a fatto la scelta "giusta"
        PlayerPrefs.Save();
    }
    public void SaveIncorrectChoice()
    {
        PlayerPrefs.SetString("AldoScelta", "no"); //"no" vuol dire che il personaggio a fatto la scelta "sbagliata"
        PlayerPrefs.Save();
    }

}
