using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InzioDialogoFromEntryLoading : MonoBehaviour
{
    public DialogueManager DM;

    public void StartDialogueDM()
    {
        DM.dialoguePanel.SetActive(true);
        DM.StartDialogue();
    }
}
