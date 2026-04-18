using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager3PlusCharacter : MonoBehaviour
{
    [System.Serializable]
    public class DialogueNode
    {
        [TextArea(3, 10)]
        public string[] dialogueLines;
        public bool hasChoices;
        public string[] choices;
        public int[] nextNodeIndices;
        public string[] animationNames;
        public bool shouldActivateInizioScelta;
        public bool shouldShowObjectCollected;
        public ObjectCollectedVersion2 objectCollectedScript;
        public bool shouldChangeScene;

        // Aggiungere la proprietà per determinare se il personaggio deve scomparire
        public List<string> charactersToDisappear; // Lista di nomi dei personaggi che devono scomparire
    }

    public TextMeshProUGUI dialogueTextBox;
    [SerializeField] private TextMeshProUGUI pulsanteF;
    public GameObject dialoguePanel;
    [SerializeField] Image dialogueImage;
    public Button[] choiceButtons;
    public List<DialogueNode> dialogueNodes;
    [SerializeField] private DizionarioFor3PlusCharacter dizionario;
    [SerializeField] private List<GameObject> personaggi;
    [SerializeField] private List<GameObject> sedie;
    [SerializeField] private bool changeScene;
    private int currentNodeIndex = 0;
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool skipTyping = false;
    [SerializeField] private float velocitàTesto = 0.02f;
    public ClientScript CS;

    private void Start()
    {
        dialoguePanel.SetActive(true);
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        ShowNode(currentNodeIndex);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isTyping)
            {
                skipTyping = true;
            }
            else
            {
                AdvanceDialogue();
            }
        }
    }

    void ShowNode(int nodeIndex)
    {
        if (nodeIndex >= 0 && nodeIndex < dialogueNodes.Count)
        {
            currentNodeIndex = nodeIndex;
            currentLineIndex = 0;
            dialoguePanel.SetActive(true);
            foreach (Button button in choiceButtons)
            {
                button.gameObject.SetActive(false);
            }
            AdvanceDialogue();
        }
        else
        {
            Debug.LogError("Invalid nodeIndex: " + nodeIndex);
        }
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueTextBox.text = "";
        skipTyping = false;

        foreach (char letter in text.ToCharArray())
        {
            if (skipTyping)
            {
                dialogueTextBox.text = text;
                break;
            }
            dialogueTextBox.text += letter;
            yield return new WaitForSeconds(velocitàTesto);
        }

        isTyping = false;
    }

    void AdvanceDialogue()
    {
        if (currentNodeIndex >= 0 && currentNodeIndex < dialogueNodes.Count)
        {
            DialogueNode node = dialogueNodes[currentNodeIndex];

            if (currentLineIndex < node.dialogueLines.Length)
            {
                string lineaCorrente = node.dialogueLines[currentLineIndex];

                if (lineaCorrente.EndsWith(":"))
                {
                    string nomePersonaggio = lineaCorrente.Substring(0, lineaCorrente.IndexOf(":"));
                    MostraPersonaggio(nomePersonaggio);
                }
                else
                {
                    StartCoroutine(TypeText(lineaCorrente));
                    dialogueImage.color = dizionario.GetColorBackgroundPanel(lineaCorrente);
                    dialogueTextBox.color = dizionario.GetColorText(lineaCorrente);
                    pulsanteF.color = dizionario.GetColorText(lineaCorrente);
                    Animator animator = dizionario.GetAnimator(lineaCorrente);
                    if (animator != null && currentLineIndex < node.animationNames.Length)
                    {
                        animator.SetBool(node.animationNames[currentLineIndex], true);
                    }
                }

                currentLineIndex++;
            }
            else
            {
                HandleNodeCompletion(node);
            }
        }
        else
        {
            Debug.LogError("Invalid currentNodeIndex: " + currentNodeIndex);
        }
    }

    void MostraPersonaggio(string nomePersonaggio)
    {
        for (int i = 0; i < personaggi.Count; i++)
        {
            if (personaggi[i].name == nomePersonaggio)
            {
                personaggi[i].SetActive(true);
                sedie[i].SetActive(true);
                break;
            }
        }
    }

    void HandleNodeCompletion(DialogueNode node)
    {
        if (node.hasChoices && node.choices.Length > 0)
        {
            ShowChoices(node);
        }
        else if (node.shouldActivateInizioScelta)
        {
            FindObjectOfType<DrinkSelection>().InizioScelta();
            EndDialogue();
        }
        else if (node.shouldShowObjectCollected)
        {
            node.objectCollectedScript.ShowPanelObjectCollected();
            EndDialogue();
        }
        else if (node.nextNodeIndices != null && node.nextNodeIndices.Length > 0)
        {
            ShowNode(node.nextNodeIndices[0]);
        }
        else if (node.shouldChangeScene)
        {
            CS.IniziaAnimazioneScomparsaCliente();
            EndDialogue();
        }
        else
        {
            // Nuovo: Se è l'ultimo nodo, fai scomparire i personaggi
            if (node.charactersToDisappear.Count > 0)
            {
                StartCharactersDisappearance(node.charactersToDisappear);
            }
            EndDialogue();
        }
    }

    // Nuova funzione per far scomparire i personaggi
    void StartCharactersDisappearance(List<string> charactersToDisappear)
    {
        foreach (string characterName in charactersToDisappear)
        {
            for (int i = 0; i < personaggi.Count; i++)
            {
                if (personaggi[i].name == characterName)
                {
                    Animator animator = personaggi[i].GetComponent<Animator>();
                    if (animator != null)
                    {
                        animator.SetBool("IsExiting", true); // Attiva l'animazione di scomparsa
                    }
                }
            }
        }
    }

    void ShowChoices(DialogueNode node)
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (i < node.choices.Length)
            {
                choiceButtons[i].gameObject.SetActive(true);
                choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = node.choices[i];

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

    void EndDialogue()
    {
        dialogueTextBox.text = "";
        dialoguePanel.SetActive(false);

        if (changeScene && dialogueNodes[currentNodeIndex].shouldChangeScene)
        {
            CS.IniziaAnimazioneScomparsaCliente();
        }

        Debug.Log("Dialogo terminato.");
    }
}

