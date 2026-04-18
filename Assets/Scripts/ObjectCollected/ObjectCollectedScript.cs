using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Sprites;
using UnityEngine.UI;
using UnityEngine.Rendering;
using JetBrains.Annotations;

public class ObjectCollectedScript : MonoBehaviour
{
    [Header("Oggetti da inserire")]
    [SerializeField] private GameObject panelObjectCollected;
    [SerializeField] private TextMeshProUGUI titolo;
    [SerializeField] private Image immagineOggetto;
    [SerializeField] private TextMeshProUGUI descrizione;
    [SerializeField] private AudioClip soundEffect;
    [SerializeField] private AudioSource src;
    [SerializeField] private string[] testoTitolo;
    [SerializeField] private Sprite[] immagineDaInserire; //array in caso bisogna mettere più immagini
    [SerializeField] private string[] testoDescrizione;
    [SerializeField] private int objectToUnlock = 0;//oggetti da sbloccare nella scena
    [SerializeField] private Animator animCliente; //animator del cliente
    [SerializeField] private GameObject dialogueBox2;
    public bool IsActiveObject = false;


    private Animator anim;
    private int index = 0;
    private bool IsSkippable = false;
    private int countObjectUnlcoked = 0;//tiene conto degli oggetti sbloccati
    

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        countObjectUnlcoked = 0;
    }
    private void Update()
    {
        if(IsSkippable) //quindi se sono passati 3 secondi
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                anim.SetBool("IsStarted", false);//nascondo il panel
                if (countObjectUnlcoked == objectToUnlock) animCliente.SetBool("IsFinished",true); //fai partire animazione scena finale
            }
                
        }
    }
    public void StartAnimationObjectCollected()
    {
        animCliente.SetBool("IsTalking", false); //il cliente è per forza l'ultima che parla prima di far comparire questo oggetto
        //inserimento paramentri a seconda dell'oggetto sbloccato
        if (index<testoTitolo.Length) titolo.text = testoTitolo[index];
        if(index<immagineDaInserire.Length) immagineOggetto.overrideSprite = immagineDaInserire[index];
        if(index < testoDescrizione.Length) descrizione.text = testoDescrizione[index];
        index++; //aggiorno l'index così da mostrare l'oggetto successivo alla prossima chiamata
        countObjectUnlcoked++;
        IsActiveObject= true;
        anim.SetBool("IsStarted", true);//inizia animazione
        dialogueBox2.SetActive(false);
        StartCoroutine(TimerCoroutine()); //dopo 3 secondi do la possibilità di premere il tasto F
    }
    public void SoundEffectObjectCollectedON()
    {
        src.clip = soundEffect;
        src.Play();
    }
    void ActionToPerform()
    {
        IsSkippable = true;
    }
    // Coroutine per gestire il timer
    IEnumerator TimerCoroutine()
    {
        // Aspetta 3 secondi
        yield return new WaitForSeconds(3);

        // Esegui l'azione
        ActionToPerform();
    }
}
