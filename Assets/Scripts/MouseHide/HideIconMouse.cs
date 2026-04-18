using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideIconMouse : MonoBehaviour
{
    void Start()
    {
        // Nasconde il cursore
        Cursor.visible = false;

        // Blocca il cursore al centro della finestra di gioco
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Per sbloccare e rendere visibile il cursore se premi il tasto "Esc"
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
