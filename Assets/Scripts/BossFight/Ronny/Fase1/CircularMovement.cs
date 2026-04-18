using System.Collections;
using UnityEngine;

public class CircularMovement : MonoBehaviour
{
    public Transform player;  // Riferimento al giocatore
    public GameObject projectilePrefab;  // Prefab del proiettile
    public float radius = 5f;  // Raggio del movimento circolare
    public float speed = 2f;  // Velocità di rotazione
    public float shootCooldown = 10f;  // Tempo tra gli spari
    public float projectileSpeed = 10f;  // Velocità del proiettile
    public int projectileCount = 3;  // Numero di proiettili da sparare

    private float angle = 0f;
    private bool isMoving = true;

    void Start()
    {
        StartCoroutine(ShootCoroutine());
    }

    void Update()
    {
        if (isMoving)
        {
            // Movimento in cerchio nel piano 2D (asse x e y)
            angle += speed * Time.deltaTime;
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;
            transform.position = new Vector3(x, y, transform.position.z);
        }
    }

    IEnumerator ShootCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(shootCooldown);  // Attendi shootCooldown secondi
            isMoving = false;  // Ferma il movimento
            yield return new WaitForSeconds(2f);  // Attendi 2 secondi prima di sparare
            for (int i = 0; i < projectileCount; i++)
            {
                ShootAtPlayer();  // Spara verso il giocatore
                yield return new WaitForSeconds(1f);  // Attendi 1 secondo tra i proiettili
            }
            isMoving = true;  // Riprendi il movimento
        }
    }

    void ShootAtPlayer()
    {
        Vector3 directionToPlayer = (player.position - transform.position).normalized;

        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        rb.velocity = new Vector2(directionToPlayer.x, directionToPlayer.y) * projectileSpeed;
    }
}
