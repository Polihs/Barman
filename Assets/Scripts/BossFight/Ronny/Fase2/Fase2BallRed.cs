using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fase2BallRed : MonoBehaviour
{
    [SerializeField] float speed;  // Velocità del movimento
    [SerializeField] GameObject pallaPrefabFase2;  // Prefab della palla
    [SerializeField] Transform arrivo;  // Punto di arrivo
    [SerializeField] Transform inizio;  // Punto di inizio
    private GameObject pallaIstanziata;
    private bool isMoving = false;

    // Funzione per istanziare e muovere la palla
    public void AttaccoFase2()
    {
        if (pallaIstanziata == null)
        {
            // Instanzia la palla nel punto di inizio
            pallaIstanziata = Instantiate(pallaPrefabFase2, inizio.position, Quaternion.identity);
            isMoving = true;
        }
    }

    void Update()
    {
        if (isMoving && pallaIstanziata != null)
        {
            StartCoroutine(MoveBall());
        }
    }

    IEnumerator MoveBall()
    {
        yield return new WaitForSeconds(2f);
        if(pallaIstanziata != null)
        {
            // Calcola la nuova posizione interpolando tra il punto di inizio e di arrivo
            Vector3 newPosition = Vector3.MoveTowards(pallaIstanziata.transform.position, arrivo.position, speed * Time.deltaTime);
            pallaIstanziata.transform.position = newPosition;

            // Se la palla raggiunge o supera il punto di arrivo, viene distrutta
            if (Vector3.Distance(pallaIstanziata.transform.position, arrivo.position) < 0.01f)
            {
                pallaIstanziata.SetActive(true);
                Destroy(pallaIstanziata);
                isMoving = false;  // Ferma il movimento
            }
        }
        
    }
}
