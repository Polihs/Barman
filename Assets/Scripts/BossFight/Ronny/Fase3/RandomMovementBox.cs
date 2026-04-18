using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMovementBox : MonoBehaviour
{
    public Vector2 areaMin; // Coordinate minime dell'area
    public Vector2 areaMax; // Coordinate massime dell'area
    public float moveInterval = 2f; // Intervallo di tempo tra i movimenti
    public float stopDuration = 1f; // Durata della pausa
    public float moveSpeed = 2f; // Velocità di movimento
    public GameObject projectilePrefab; // Prefab del proiettile
    public Transform[] spawners; // Array di trasformazioni degli spawner
    public float projectileSpeed = 5f; // Velocità del proiettile
    public AudioSource src;

    private bool isMoving = true;
    private Vector3 targetPosition;

    // Direzioni predefinite per i proiettili
    private Vector2[] directions = new Vector2[]
    {
        Vector2.up,      // Direzione su
        Vector2.down,    // Direzione giù
        Vector2.left,    // Direzione sinistra
        Vector2.right    // Direzione destra
    };

    public void AttaccoFase3()
    {
        StartCoroutine(MoveAndShoot());
    }

    IEnumerator MoveAndShoot()
    {
        while (true)
        {
            if (isMoving)
            {
                // Genera una posizione target casuale
                targetPosition = new Vector3(
                    Random.Range(areaMin.x, areaMax.x),
                    Random.Range(areaMin.y, areaMax.y),
                    transform.position.z
                );

                float elapsedTime = 0f;
                Vector3 startingPosition = transform.position;

                // Muovi l'oggetto verso la posizione target
                while (elapsedTime < moveInterval)
                {
                    transform.position = Vector3.Lerp(startingPosition, targetPosition, elapsedTime / moveInterval);
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

                transform.position = targetPosition;
                isMoving = false;
                yield return new WaitForSeconds(stopDuration);
            }
            else
            {
                // Spara proiettili dai quattro spawner
                ShootFromSpawners();
                yield return new WaitForSeconds(stopDuration);
                isMoving = true;
            }
        }
    }

    void ShootFromSpawners()
    {
        // Cicla attraverso ogni spawner e assegna una direzione diversa per ogni proiettile
        for (int i = 0; i < spawners.Length && i < directions.Length; i++)
        {
            // Crea il proiettile
            GameObject projectile = Instantiate(projectilePrefab, spawners[i].position, spawners[i].rotation);

            // Aggiungi forza al proiettile per farlo muovere nella direzione specifica
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = directions[i] * projectileSpeed; // Usa una direzione diversa per ogni spawner
                src.Play();
            }
        }
    }
}
