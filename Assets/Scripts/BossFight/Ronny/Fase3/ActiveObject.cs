using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveObject : MonoBehaviour
{
    public GameObject OggettoFase3;

    public void AttivaOggetto()
    {
        OggettoFase3.SetActive(true);
    }
}
