using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowCursor : MonoBehaviour
{
    void Start()
    {
        // Mostra il cursore e sblocca il movimento
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
