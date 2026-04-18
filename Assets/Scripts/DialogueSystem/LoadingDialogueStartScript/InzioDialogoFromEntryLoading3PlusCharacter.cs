using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InzioDialogoFromEntryLoading3PlusCharacter : MonoBehaviour
{
    public DialogueManager3PlusCharacter DM;

    public void StartDialogueDM()
    {
        DM.dialoguePanel.SetActive(true);
        DM.StartDialogue();
    }
}
