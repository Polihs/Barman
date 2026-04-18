using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Life : MonoBehaviour
{
    [SerializeField] float hp; //tot 6k
    [SerializeField] float damageFromBarman = 5f;
    //trianogolo fase 1
    [Header("Fase 1 oggetti")]
    [SerializeField] GameObject TrianglePhase1;
    //sbarra fase 2
    [Header("Fase 2 oggetti")]
    public SbarreFase2 SF2; //riferimento script fase 2 sbarre
    [SerializeField] GameObject Sbarre;
    [Header("Fase 3 oggetti")]
    //palla fase 3
    [SerializeField] RandomMovement RM;
    [SerializeField] ActiveObject AO;
    [SerializeField] GameObject boxSpara;
    [SerializeField] RandomMovementBox RMB;
    [SerializeField] GameObject Fantasma;
    [Header("Death & Post death variable")]
    //variabile usata per la morte
    public float vitaAggiornata;
    //oggetti presi per il fianale
    public Animator anim_LoadingScreen;
    public GameObject text_VitaGiocatore;
    [Header("Audio Source & Clip")]
    public AudioSource src;
    public AudioClip PreparationAttack_audio;
    public AudioClip Attack_audio;
    public AudioClip Angry_audio;

    private SpriteRenderer Ronny;
    private bool attacking=false;
    private bool attacco1=true;
    private bool attacco2 = true;
    private bool attacco3 = true;
    private bool loseLife = true;
    private bool fase2Andata = false;
    private bool fase3Andata = false;
    private Animator anim;
    private BoxCollider2D bx;
    public bool iniziato = false;
    private void Start()
    {
        vitaAggiornata = hp;
        Ronny = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        bx = GetComponent<BoxCollider2D>();
        iniziato = false;
    }

    public void IniziaCombattimento() //comparsa triangolo
    {
       TrianglePhase1.SetActive(true); // mostro oggetto trinagolo fase1
    }
    void CambiaScenaAttivaLoadingScreen() //richimato nell'animation FinalDeath
    {
        anim_LoadingScreen.SetBool("IsLoading", true);
        text_VitaGiocatore.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        Debug.Log(vitaAggiornata);
        if (iniziato)//viene richiamato nello script MovementBarman
        {
            if (vitaAggiornata > (hp / 3) * 2 && vitaAggiornata <= hp && !attacking) //2/3 della vita
            {
                //animazione fase 1
                anim.SetInteger("numRonny", 1);//prepara attacco
                attacking = true;

            }
            else if (vitaAggiornata > (hp / 3) && vitaAggiornata <= (hp / 3) * 2 && !attacking) //50% della vita
            {
                //animazione fase 2
                anim.SetInteger("numRonny", 3);//prepara attacco
                attacking = true;
                if (!fase2Andata)
                {
                    fase2Andata= true;
                    Sbarre.SetActive(true);
                }
                
            }
            else if (vitaAggiornata > 0 && vitaAggiornata <= hp / 3 && !attacking) //1/3
            {
                //animazione fase 3
                if (!fase3Andata)
                {
                    anim.SetInteger("numRonny", 4);
                    attacking = true;
                }
            }
            else if (vitaAggiornata <= 0) //non ha più vita
            {
                //animazione morte e cambio scena
                Debug.Log("morto Ronny");
                anim.SetInteger("numRonny", 5);//final death animation
                AudioArrabiatoMorte();
            }

            if (vitaAggiornata <= (hp / 3) * 2 && attacco1)
            {
                //animazione morte1
                anim.SetInteger("numRonny", 10);
                AudioArrabiatoMorte();
                TrianglePhase1.SetActive(false); //nascondo oggetto triangolo fase1
                attacco1 = false;
                loseLife = false;
                bx.isTrigger = true;
            }
            if (vitaAggiornata <= (hp / 3) && attacco2)
            {
                //animazione morte2
                anim.SetInteger("numRonny", 10);
                AudioArrabiatoMorte();
                Sbarre.SetActive(false);
                attacco2 = false;
                loseLife = false;
                bx.isTrigger = true;
            }
            if (vitaAggiornata <= 0 && attacco3)
            {
                //animazione morte3
                //anim.SetInteger("numRonny", 10);
                AO.gameObject.SetActive(false);
                boxSpara.SetActive(false);
                Fantasma.SetActive(false);
                attacco3 = false;
                loseLife = false;
                bx.isTrigger = true;
            }
        }
    }

    public void AnimazioneAttacco() //richiamata nell'animation de preparazione attacco 1/2/3
    {
        anim.SetInteger("numRonny", 2);
        src.clip = Attack_audio;
        src.Play();
    }
    public void TornaIdleDopoAttacco()
    {
        anim.SetInteger("numRonny", 0);
        StartCoroutine(PuoAttaccare());
    }
    private void AudioArrabiatoMorte()
    {
        src.clip = Angry_audio;
        src.Play();
    }
    IEnumerator PuoAttaccare() //pausa tra un attacco e l'altro
    {
        yield return new WaitForSeconds(5f);
        attacking = false;
        loseLife = true;
        bx.isTrigger = false;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "bullet")
        {
            if (loseLife)
            {
                vitaAggiornata -= damageFromBarman;
                Traparente();
            }   
        }
    }

    void Traparente()
    {
        // Ottieni il colore corrente del SpriteRenderer
        Color color = Ronny.color;

        // Modifica il valore alpha del colore
        color.a = Mathf.Clamp(.8f, 0f, 1f); // Assicurati che il valore sia compreso tra 0 (completamente trasparente) e 1 (completamente opaco)

        // Imposta il colore modificato
        Ronny.color = color;
        Invoke("nonTrasparente", .1f);
    }
    void nonTrasparente()
    {
        // Ottieni il colore corrente del SpriteRenderer
        Color color = Ronny.color;

        // Modifica il valore alpha del colore
        color.a = Mathf.Clamp(1f, 0f, 1f); // Assicurati che il valore sia compreso tra 0 (completamente trasparente) e 1 (completamente opaco)

        // Imposta il colore modificato
        Ronny.color = color;
    }
    public void AvviaFase2SecondoAttacco()
    {
        SF2.AttaccoSbarreFase2();
    }
    public void AvviaFase3()
    {
        fase3Andata= true;
        Fantasma.SetActive(true);
        boxSpara.SetActive(true);
        RMB.AttaccoFase3();
        AO.AttivaOggetto();
        RM.AttaccoFase3();
    }
}
