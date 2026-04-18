using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SbarreFase2 : MonoBehaviour
{
    public GameObject[] positions;  // Array di GameObject per le posizioni
    public GameObject sbarraPrefab;  // Prefab della sbarra

    public void AttaccoSbarreFase2()
    {
        StartCoroutine(ShowWarningAndMove());
    }

    IEnumerator ShowWarningAndMove()
    {
        // Scegli una posizione randomica dall'array di posizioni
        int randomIndex = Random.Range(0, positions.Length);
        GameObject targetPosition = positions[randomIndex];

        // Mostra l'avviso cambiando la trasparenza
        SpriteRenderer sr = targetPosition.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.10f);  // Imposta la trasparenza al 10%
        yield return new WaitForSeconds(2f);  // Attendi 2 secondi
        sr.color = originalColor;  // Ripristina la trasparenza originale

        // Crea la sbarra nella posizione scelta
        GameObject sbarra = Instantiate(sbarraPrefab, targetPosition.transform.position, Quaternion.identity);

        // Distruggi la sbarra dopo 2 secondi
        Destroy(sbarra, 2f);
    }
}
