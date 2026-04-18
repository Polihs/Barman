using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PremiUnTastoPerContinuareScript : MonoBehaviour
{
    [SerializeField] private GameObject GB_PremiUnQualsiasiPulsantePerContinuare;
    [SerializeField] private Animator anim_ButtonMenu;

    // Update is called once per frame
    void Update()
    {
        // Scorre tutti i tasti possibili
        foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
        {
            // Verifica se il tasto è stato premuto in questo frame
            if (Input.GetKeyDown(keyCode))
            {
                // Ignora i tasti del mouse
                if (keyCode != KeyCode.Mouse0 && keyCode != KeyCode.Mouse1 && keyCode != KeyCode.Mouse2 && keyCode != KeyCode.Mouse3 && keyCode != KeyCode.Mouse4 && keyCode != KeyCode.Mouse5 && keyCode != KeyCode.Mouse6)
                {
                    // Esegui le azioni solo se non è un tasto del mouse
                    anim_ButtonMenu.SetBool("IsShowing", true);
                    GB_PremiUnQualsiasiPulsantePerContinuare.SetActive(false);
                    break; // Esci dal ciclo una volta che un tasto è stato premuto
                }
            }
        }
    }
}
