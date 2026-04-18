using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClientScript : MonoBehaviour
{
    [SerializeField] private bool nonScomparire = false; //se il personaggio non deve scomparire al cambio di scena imposta il valore a true
    /*Per far partire l'animazione del caricamento d'uscita*/
    public Animator loadigScreenAnimExit;
    public void StartLoadingExit()
    {
        loadigScreenAnimExit.SetBool("IsLoading", true);
    }

    //viene richiamato negli script (DrinkSelection e DialogueManager)
    public void IniziaAnimazioneScomparsaCliente()
    {
        if(nonScomparire)
        {
            StartLoadingExit();
        }
        else
        {
            Animator animCliente = GetComponent<Animator>();
            animCliente.SetBool("IsExiting", true);
        }
    } 
    
    //viene richiamato nel bottone così da impsotare il bool
    public void SetBoolNonScomparire(bool scompareCliente)
    {
        nonScomparire = scompareCliente;
    }
}
