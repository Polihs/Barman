using System.Collections;
using UnityEngine;

public class RandomBallSpawn : MonoBehaviour
{
    // Variabili regolabili
    public GameObject ballPrefab;   // Il prefab della palla da instanziare
    public GameObject WarningPrefab; // Prefab Warning, per avvisare il giocatore dove sta per comparire
    public float growSpeed = 0.1f;  // Velocità di crescita della palla
    public float maxSize = 3f;      // Dimensione massima prima che la palla scompaia
    public float lifetime = 3f;     // Durata di vita della palla prima di scomparire

    // Limiti dell'area (quadrato) in cui la palla può apparire
    public Vector2 minBounds = new Vector2(-5f, -5f); // Limiti inferiori (sinistra e basso)
    public Vector2 maxBounds = new Vector2(5f, 5f);   // Limiti superiori (destra e alto)

    public void SpawnBall()
    {
        // Genera una posizione casuale all'interno dei limiti specificati
        Vector3 randomPosition = new Vector3(Random.Range(minBounds.x, maxBounds.x), Random.Range(minBounds.y, maxBounds.y), 0);
        //spawn Warnign message before make it show
        GameObject newWarnign = Instantiate(WarningPrefab, randomPosition, Quaternion.identity);
        //faccio comparire il blackhole dopo 2 secondo
        StartCoroutine(SpawnOnWarningPosition(randomPosition,newWarnign));
    }
    IEnumerator SpawnOnWarningPosition(Vector3 randomPosition, GameObject newWarning)
    {
        //aspetto 2 secondi prima di farlo comparire
        yield return new WaitForSeconds(1f);
        //distruggo l'avviso
        Destroy(newWarning);
        // Instanzia il prefab della palla nella posizione casuale
        GameObject newBall = Instantiate(ballPrefab, randomPosition, Quaternion.identity);
        // Avvia la routine di crescita della palla
        StartCoroutine(GrowAndDisappear(newBall));
    }
    IEnumerator GrowAndDisappear(GameObject ball)
    {
        float currentLifetime = 0f;
        Vector3 initialScale = ball.transform.localScale;

        // Cresci la palla fino a raggiungere la dimensione massima
        while (currentLifetime < lifetime)
        {
            currentLifetime += Time.deltaTime;

            // Incrementa la dimensione della palla
            ball.transform.localScale += Vector3.one * growSpeed * Time.deltaTime;

            // Se la dimensione massima è stata raggiunta, termina il ciclo
            if (ball.transform.localScale.x >= maxSize)
            {
                break;
            }

            yield return null;
        }

        // Aspetta un attimo e poi distruggi la palla
        yield return new WaitForSeconds(1f);
        Destroy(ball);
    }
}
