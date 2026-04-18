using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DistruggiInScena : MonoBehaviour
{
    public GameObject Protagonista;
    public void DistruggiPersonaggioEFaiComparireIlGiocabile()
    {
        Protagonista.SetActive(true);
        Destroy(gameObject);
    }
}
