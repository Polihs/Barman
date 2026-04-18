using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectCollectedVersion2 : MonoBehaviour
{
    [Header("Oggetti da inserire")]
    [SerializeField] private GameObject panelObjectCollected;
    [SerializeField] private TextMeshProUGUI titolo;
    [SerializeField] private Image immagineOggetto;
    [SerializeField] private TextMeshProUGUI descrizione;
    [SerializeField] private AudioClip soundEffect;
    [SerializeField] private AudioSource src;
    [SerializeField] private Animator Anim_oggettoCollezione;
    [Header("String da inserire nel panel")]
    [SerializeField] private string[] testoTitolo;
    [SerializeField] private Sprite[] immagineDaInserire; //array in caso bisogna mettere più immagini
    [TextArea(3, 10)]
    [SerializeField] private string[] testoDescrizione;
    [Header("Continuare dialogo, come script inserire quello da cui far partire il dialogo e mettere il bool a true")]
    [SerializeField] private bool continueDialogueAfterPanelShowed = false; //indica se dopo il panel bisogna far continuare il dialogo
    [SerializeField] private DialogueManager DM; //riferimento allo script dialogue manager da far partire
    [Header("Inserire script del client per far terminare la scena")]
    public ClientScript CS; //refernce allo script del client



    private int index = 0;
    private bool IsSkippable = false;

    private void Update()
    {
        if (IsSkippable) //quindi se sono passati 3 secondi
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                Anim_oggettoCollezione.SetBool("IsStarted", false);//nascondo il panel
                if (continueDialogueAfterPanelShowed && DM!=null)
                {
                    DM.StartDialogue();
                }
                else
                {
                    //inizia l'animazione del cambia scena facendo scomparire il client
                    CS.IniziaAnimazioneScomparsaCliente();
                }
            }

        }
    }
    public void ShowPanelObjectCollected()
    {
        panelObjectCollected.SetActive(true);
        //inserimento paramentri nel panel
        titolo.text = testoTitolo[index];
        immagineOggetto.overrideSprite = immagineDaInserire[index];
        descrizione.text = testoDescrizione[index];
        Anim_oggettoCollezione.SetBool("IsStarted", true);//inizia animazione panel
        StartCoroutine(SoundEffectObjectCollectedON());
        StartCoroutine(TimerCoroutine()); //dopo 3 secondi do la possibilità di premere il tasto F
    }
    IEnumerator SoundEffectObjectCollectedON()
    {
        yield return new WaitForSeconds(0.7f);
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
