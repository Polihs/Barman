using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Sprites;
using UnityEngine.UI;


public class DialogueSystemStatic : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private GameObject DialogueBox;
    [SerializeField] private Image panelImage;
    [SerializeField] private GameObject multiChoiceBox;// riferimento per il cambio dialogo
    public DizionarioBakcroundColorDIalogue dizionario;


    [SerializeField] private string[] lines;
    [SerializeField] private float textSpeed;

    private int index;
    // Start is called before the first frame update
    void Start()
    {
        textComponent.text = string.Empty;
        DialogueBox.SetActive(false);
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            if(textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
                
            }
        }
    }

    void StartDialogue()
    {
        DialogueBox.SetActive(true);

        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach(char c in lines[index].ToCharArray())
        {
            //cambio colore dello sfondo di chi parla
            panelImage.color = dizionario.GetColorBackgroundPanel(lines[index]);
            textComponent.color = dizionario.GetColorText(lines[index]);
            dizionario.GetAnimator(lines[index]).SetBool("IsTalking", true);
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
        
    }

    void NextLine()
    {
        if(index < lines.Length -1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            DialogueBox.SetActive(false);
            if (multiChoiceBox != null) multiChoiceBox.SetActive(true);
        }
    }
}
