using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideInterface : MonoBehaviour
{
    public Life l; //richimao lo script di ronny
    private void Update()
    {
        Time.timeScale = 0f; //fermo il gioco
        if (Input.GetKeyDown(KeyCode.A))
        {
            Time.timeScale = 1f; //riprendo il gioco
            l.iniziato= true; //inizia combattimento
            l.IniziaCombattimento();
            Destroy(gameObject);
        }
    }
}
