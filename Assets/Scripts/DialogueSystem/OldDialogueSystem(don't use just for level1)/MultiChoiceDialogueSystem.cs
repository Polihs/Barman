using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Sprites;
using UnityEngine.UI;

public class MultiChoiceDialogueSystem : MonoBehaviour
{
    [SerializeField] private GameObject multiChoiceBox;
    [SerializeField] private TextMeshProUGUI textComponent2;
    [SerializeField] private Image panelImage;
    [SerializeField] private GameObject scelteOggetto;
    public ObjectCollectedScript scriptObjectCollectedReference; //può essere vuoto
    [SerializeField] GameObject PanelObjectCollected;
    public DizionarioBakcroundColorDIalogue dizionario;



    [SerializeField] private string[] lines2;
    [SerializeField] private float textSpeed2;

    [SerializeField] private string lastLineDialogBox;
    private int index2;
    private int dialogueStarted = 0;//dialogo non iniziato
    private bool IsChoiceMade = false;
    // Start is called before the first frame update
    void Start()
    {
        multiChoiceBox.SetActive(false);
        //mostro ultima linea della DialogBox
        panelImage.color = dizionario.GetColorBackgroundPanel(lastLineDialogBox);
        textComponent2.color = dizionario.GetColorText(lastLineDialogBox);
        textComponent2.text = lastLineDialogBox;
        IsChoiceMade = false;
        if (PanelObjectCollected != null) PanelObjectCollected.SetActive(false); //pannello oggetto collezionato
    }

    public void Choice0()
    {
        dizionario.GetAnimator(lines2[index2]).SetBool("IsTalking", true);
        textComponent2.color = dizionario.GetColorText(textComponent2.text);
        textComponent2.text = "Dio: Exactly!";
        panelImage.color = dizionario.GetColorBackgroundPanel(textComponent2.text);
        scelteOggetto.SetActive(false);
        IsChoiceMade = true;
        if (PanelObjectCollected != null) PanelObjectCollected.SetActive(true); //pannello oggetto collezionato
    }
    public void Choice1()
    {
        dizionario.GetAnimator(lines2[index2]).SetBool("IsTalking", true);
        textComponent2.color = dizionario.GetColorText(textComponent2.text);
        textComponent2.text = "Dio: No no! You must ascend to Heaven!";
        panelImage.color = dizionario.GetColorBackgroundPanel(textComponent2.text);
        scelteOggetto.SetActive(false);
        IsChoiceMade = true;
        if (PanelObjectCollected != null) PanelObjectCollected.SetActive(true); //pannello oggetto collezionato

    }
    private void Update()
    {
        if (multiChoiceBox.activeSelf)
        {
            if (dialogueStarted == 1)
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    if (textComponent2.text == lines2[index2])
                    {
                        NextLine();
                    }
                    else
                    {
                        StopAllCoroutines();
                        textComponent2.text = lines2[index2];
                    }
                }
            }
            else if(dialogueStarted == 0 && IsChoiceMade)
            {
                //StartDialogue2();
                dialogueStarted = 1;//dialogo iniziato
            }
                
        }else if(index2 == lines2.Length - 1)
        {
            multiChoiceBox.SetActive(false);
        }
    }

    void StartDialogue2()
    { 
        index2 = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines2[index2].ToCharArray())
        {
            //cambio colore dello sfondo di chi parla
            panelImage.color = dizionario.GetColorBackgroundPanel(lines2[index2]);
            textComponent2.color = dizionario.GetColorText(lines2[index2]);
            dizionario.GetAnimator(lines2[index2]).SetBool("IsTalking", true);
            textComponent2.text += c;
            yield return new WaitForSeconds(textSpeed2);
        }

    }

    void NextLine()
    {
        if (index2 < lines2.Length - 1)
        {
            index2++;
            textComponent2.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            multiChoiceBox.SetActive(false);
            if (scriptObjectCollectedReference != null && !scriptObjectCollectedReference.IsActiveObject) scriptObjectCollectedReference.StartAnimationObjectCollected();//mostro panel oggetto collezionato
            else Debug.Log("manca lo script nella reference o l'oggetto è attivo");

        }
    }
}
