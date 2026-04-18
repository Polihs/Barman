using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DrinkSelection : MonoBehaviour
{
    [Header("Selezione tra cup and drink")]
    [SerializeField] private GameObject cupSelection;
    [SerializeField] private GameObject drinkSelection;
    [SerializeField] private GameObject NoScriptDrinkMakingObject;
    [Header("Ci devono essere 6 stringhe nell'array e devono essere messe nell'ordine giusto")]
    [SerializeField] private string[] nomeCupandDrink;//massimo 6 e metterli in ordine a seconda delle immagini sprite
    [Header("Ci devono essere 3 sprite nell'array e devono essere messe nell'ordine giusto")]
    [SerializeField] private Sprite[] spriteTazze;//massimo 3 sprite
    [Header("Panel dialogo")]
    [SerializeField] private GameObject DialogueBoxGameObject;
    [SerializeField] private Image DialogBoxImage;
    [SerializeField] private TextMeshProUGUI testo;
    [Header("Tazza sprite da far comparire sul balcone")]
    [SerializeField] private GameObject Cup;
    [SerializeField] private DizionarioBakcroundColorDIalogue dizionario;
    [Header("Continuare dialogo (default a false)")] //lasciare vuoto se non vuoi continuare in entrambi
    [SerializeField] private bool continuareDialogo = false;
    [SerializeField] private DialogueManager DM;
    [Header("Inserire lo script ClientScript da Client")]
    public ClientScript CS;
    [Header("Inserire l'oggetto se bisogna distruggerlo perchè bisogna avviare un altro dialogo")]
    public GameObject DialogueBoxPrecedente;
    public GameObject DrinkMaking;

    private int i = 0;
    private string tazzaScelta;
    private string drinkScelto;
    private Sprite tazzaSceltaSprite;
    private bool canSkip = false;
    // Start is called before the first frame update
    void Start()
    {
        cupSelection.SetActive(false);
        drinkSelection.SetActive(false);
        DialogueBoxGameObject.SetActive(false);
        NoScriptDrinkMakingObject.SetActive(false);
        Cup.SetActive(false);
    }
    private void Update()
    {
        if (canSkip)
        {
            if (Input.GetKeyUp(KeyCode.F))
            {
                DialogueBoxGameObject.SetActive(false);
                NoScriptDrinkMakingObject.SetActive(false);
                Cup.SetActive(false);
                drinkSelection.SetActive(false);
                cupSelection.SetActive(false);
                if (continuareDialogo)
                {
                    DM.StartDialogue();//inizia dialogo nello script (di norma si trova nell'oggetto dialogue box lo script)
                    Destroy(DialogueBoxPrecedente);
                    Destroy(NoScriptDrinkMakingObject);
                }
                else
                {
                    CS.IniziaAnimazioneScomparsaCliente();
                    Destroy(NoScriptDrinkMakingObject);
                    //carica scena successiva/attiva animazione cambio scena/ attiva animazione scomparsa personaggio poi fare script in cui attivare il cambio scena (l'animazione)
                }

            }
        }
    }
    public void InizioScelta()
    {
        if (i == 0)
        {
            NoScriptDrinkMakingObject.SetActive(true);
            cupSelection.SetActive(true);
            i = 3;
        }
    }

    //ogni funzione si riferisce al bottone cliccato
    public void cup1()
    {
        tazzaScelta =  nomeCupandDrink[0];
        tazzaSceltaSprite = spriteTazze[0];
        drinkSelection.SetActive(true);
        cupSelection.SetActive(false);
    }
    public void cup2()
    {
        tazzaScelta = nomeCupandDrink[1];
        tazzaSceltaSprite = spriteTazze[1];
        drinkSelection.SetActive(true);
        cupSelection.SetActive(false);
    }
    public void cup3()
    {
        tazzaScelta = nomeCupandDrink[2];
        tazzaSceltaSprite = spriteTazze[2];
        drinkSelection.SetActive(true);
        cupSelection.SetActive(false);
    }
    public void drink1()
    {
        drinkScelto = nomeCupandDrink[3];
        drinkSelection.SetActive(false);
        DiscorsoFinale();
    }
    public void drink2()
    {
        drinkScelto = nomeCupandDrink[4];
        drinkSelection.SetActive(false);
        DiscorsoFinale();
    }
    public void drink3()
    {
        drinkScelto = nomeCupandDrink[5];
        drinkSelection.SetActive(false);
        DiscorsoFinale();
    }

    //discorso ultimo per presentare il drink
    void DiscorsoFinale()
    {
        DialogueBoxGameObject.SetActive(true);
        string testoFinale = "Barman: Here's the " + tazzaScelta + " " + drinkScelto + ".";
        testo.text= testoFinale;
        DialogBoxImage.color = dizionario.GetColorBackgroundPanel(testoFinale);
        testo.color = dizionario.GetColorText(testoFinale);
        dizionario.GetAnimator(testoFinale).SetBool("IsTalking", true);
        Cup.SetActive(true);
        SpriteRenderer spriteRenderer = Cup.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = tazzaSceltaSprite;
        skip();
        dizionario.GetAnimator(testoFinale).SetBool("IsTalking", false);
    }

    private void skip()
    {
        canSkip = true;
    }
}
