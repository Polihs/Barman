using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [System.Serializable]
    public class DialogueNode
    {
        [TextArea(3, 10)]
        public string[] dialogueLines; // Array di linee di dialogo
        public bool hasChoices; // Se il nodo ha delle scelte
        public string[] choices; // Testi delle scelte
        public int[] nextNodeIndices; // Indici dei nodi successivi in base alla scelta
        public string[] animationNames; // Array dei nomi delle animazioni, una per ogni linea di dialogo
        public bool shouldActivateInizioScelta; // Se attivare la funzione InizioScelta() al termine del nodo
        public bool shouldShowObjectCollected; // Se mostrare l'oggetto ObjectCollectedVersion2 al termine del nodo
        public ObjectCollectedVersion2 objectCollectedScript; // Riferimento allo script ObjectCollectedVersion2
        public bool shouldChangeScene; // proprietà per decidere se cambiare scena alla fine del nodo
    }


    public TextMeshProUGUI dialogueTextBox; // La textbox del dialogo
    [SerializeField] private TextMeshProUGUI pulsanteF; //premi f per continuare textbox
    public GameObject dialoguePanel; // Il panel che contiene la textbox e altre UI elements
    [SerializeField] Image dialogueImage;
    public Button[] choiceButtons; // I bottoni delle scelte
    public List<DialogueNode> dialogueNodes; // Lista dei nodi del dialogo
    [SerializeField] private DizionarioBakcroundColorDIalogue dizionario;
    [Header("se attivo, dopo l'ultimo nodo attiva l'animazione per far cambiare scena")]
    [SerializeField] private bool changeScene;//se true attiva l'animazione per cambiare scena (attiva l'animazione del cliente)
    //public Animator animator; // Riferimento all'Animator

    private int currentNodeIndex = 0; // Indice del nodo corrente
    private int currentLineIndex = 0; // Indice della linea di dialogo corrente
    private bool isTyping = false; // Flag per il controllo della digitazione
    private bool skipTyping = false; // Flag per interrompere la digitazione
    [SerializeField] private float velocitàTesto = 0.02f;
    [Header("Inserire lo script ClientScript da Client")]
    public ClientScript CS;

    private void Start()
    {
        dialoguePanel.SetActive(true);
    }
    //richiamato nell'animazione del caricamento iniziale
    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        ShowNode(currentNodeIndex);
    }
    void Update()
    {
        // Avanza il dialogo quando si preme il tasto 'F'
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isTyping)
            {
                skipTyping = true; // Interrompe la scrittura
            }
            else
            {
                AdvanceDialogue();
            }
        }
    }

    // Mostra il nodo corrente del dialogo
    void ShowNode(int nodeIndex)
    {
        if (nodeIndex >= 0 && nodeIndex < dialogueNodes.Count)
        {
            currentNodeIndex = nodeIndex;
            currentLineIndex = 0;

            // Attiva il panel e la textbox
            dialoguePanel.SetActive(true);

            // Nasconde i bottoni delle scelte finché non è necessario
            foreach (Button button in choiceButtons)
            {
                button.gameObject.SetActive(false);
            }

            // Avvia la visualizzazione della prima linea di dialogo
            AdvanceDialogue();
        }
        else
        {
            Debug.LogError("Invalid nodeIndex: " + nodeIndex);
        }
    }

    // Coroutine per visualizzare il testo una lettera alla volta
    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueTextBox.text = "";
        skipTyping = false;

        foreach (char letter in text.ToCharArray())
        {
            if (skipTyping)
            {
                // Mostra immediatamente il testo se skipTyping è true
                dialogueTextBox.text = text;
                break;
            }
            dialogueTextBox.text += letter;
            yield return new WaitForSeconds(velocitàTesto); // Ritardo tra una lettera e l'altra
        }

        isTyping = false;
    }

    // Avanza al prossimo dialogo o mostra le scelte
    void AdvanceDialogue()
    {
        if (currentNodeIndex >= 0 && currentNodeIndex < dialogueNodes.Count)
        {
            DialogueNode node = dialogueNodes[currentNodeIndex];

            // Debugging per verificare lo stato corrente
            Debug.Log($"CurrentNodeIndex: {currentNodeIndex}, CurrentLineIndex: {currentLineIndex}");
            Debug.Log($"DialogueLines Length: {node.dialogueLines.Length}, AnimationNames Length: {node.animationNames.Length}");

            if (currentLineIndex < node.dialogueLines.Length)
            {
                // Avanza alla prossima linea di dialogo
                StartCoroutine(TypeText(node.dialogueLines[currentLineIndex]));
                currentLineIndex++;
                dialogueImage.color = dizionario.GetColorBackgroundPanel(node.dialogueLines[currentLineIndex - 1]); //setto il colore del panel
                dialogueTextBox.color = dizionario.GetColorText(node.dialogueLines[currentLineIndex - 1]); //setto il colore della textBox
                pulsanteF.color = dizionario.GetColorText(node.dialogueLines[currentLineIndex - 1]); //setto il colore della textBox
                dizionario.GetAnimator(node.dialogueLines[currentLineIndex - 1]).SetBool(node.animationNames[currentLineIndex - 1], true); //setto l'animator
            }
            else
            {
                // Verifica se ci sono scelte o nodi successivi
                if (node.hasChoices && node.choices.Length > 0)
                {
                    // Mostra le scelte se presenti
                    ShowChoices(node);
                }
                else if (node.shouldActivateInizioScelta)
                {
                    // Chiama la funzione InizioScelta() e termina il dialogo
                    FindObjectOfType<DrinkSelection>().InizioScelta();
                    EndDialogue();
                }
                else if (node.shouldShowObjectCollected)
                {
                    // Chiama la funzione ShowPanelObjectCollected e termina il dialogo
                    node.objectCollectedScript.ShowPanelObjectCollected();
                    EndDialogue();
                }
                else if (node.nextNodeIndices != null && node.nextNodeIndices.Length > 0)
                {
                    // Passa al prossimo nodo se esiste
                    int nextNodeIndex = node.nextNodeIndices.Length > 0 ? node.nextNodeIndices[0] : -1;
                    if (nextNodeIndex >= 0 && nextNodeIndex < dialogueNodes.Count)
                    {
                        ShowNode(nextNodeIndex);
                    }
                    else
                    {
                        Debug.LogError("Invalid nextNodeIndex: " + nextNodeIndex);
                        EndDialogue();
                    }
                }
                else if (node.shouldChangeScene)
                {
                    // Se il nodo ha la proprietà shouldChangeScene attiva, cambia scena
                    CS.IniziaAnimazioneScomparsaCliente();
                    EndDialogue();
                }
                else
                {
                    // Termina il dialogo se non ci sono scelte e nessun nodo successivo
                    EndDialogue();
                }
            }
        }
        else
        {
            Debug.LogError("Invalid currentNodeIndex: " + currentNodeIndex);
        }
    }


    // Mostra le scelte disponibili
    void ShowChoices(DialogueNode node)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < node.choices.Length)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = node.choices[i];

                // Verifica la presenza di nextNodeIndices per la scelta
                if (i < node.nextNodeIndices.Length)
                {
                    int nextNodeIndex = node.nextNodeIndices[i];
                    choiceButtons[i].onClick.RemoveAllListeners();
                    choiceButtons[i].onClick.AddListener(() => OnChoiceSelected(nextNodeIndex));
                }
                else
                {
                    Debug.LogError("nextNodeIndices array is shorter than choices array.");
                }
            }
            else
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }
    }

    // Gestisce la scelta dell'utente
    void OnChoiceSelected(int nextNodeIndex)
    {
        if (nextNodeIndex >= 0 && nextNodeIndex < dialogueNodes.Count)
        {
            foreach (Button button in choiceButtons)
            {
                button.gameObject.SetActive(false);
            }
            ShowNode(nextNodeIndex);
        }
        else
        {
            Debug.LogError("Invalid nextNodeIndex: " + nextNodeIndex);
        }
    }

    // Termina il dialogo
    void EndDialogue()
    {
        // Pulisce la casella di testo
        dialogueTextBox.text = "";
        // Disattiva il panel e la textbox
        dialoguePanel.SetActive(false);

        // Controlla se il nodo corrente deve cambiare la scena
        if (changeScene && dialogueNodes[currentNodeIndex].shouldChangeScene)
        {
            CS.IniziaAnimazioneScomparsaCliente();
            // Attiva animazione per far scomparire cliente e quindi iniziare tutta la serie di attività per cambiare scena
        }
        Debug.Log("Dialogo terminato.");
    }
}
