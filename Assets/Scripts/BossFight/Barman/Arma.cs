using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arma : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab; // Prefab del proiettile
    [SerializeField] Transform firePoint; // Punto di partenza del proiettile
    [SerializeField] float bulletSpeed = 10f; // Velocità del proiettile
    [SerializeField] float fireRate = 0.2f; // Intervallo tra un colpo e l'altro (raffica)

    private Animator anim;
    private bool isShooting = false;
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        // Controlla se il giocatore preme il tasto per sparare (es. il tasto sinistro del mouse o la barra spaziatrice)
        if (Input.GetButtonDown("Fire1") && !isShooting) // "Fire1" è il tasto sinistro del mouse
        {
            anim.SetInteger("numBarman", 1); //spara
            StartCoroutine(FireBurst());
        }
        
    }

    // Coroutine per gestire la raffica
    IEnumerator FireBurst()
    {
        isShooting = true; // Impedisce che la coroutine venga riavviata finché non termina

        while (Input.GetButton("Fire1")) // Mantiene lo sparo finché il pulsante è premuto
        {
            anim.SetInteger("numBarman", 1); //spara
            // Crea il proiettile
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            // Aggiungi forza al proiettile
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            rb.velocity = firePoint.right * bulletSpeed;

            // Attendi il tempo tra un colpo e l'altro
            yield return new WaitForSeconds(fireRate);
        }

        isShooting = false;
        anim.SetInteger("numBarman", 0); //idle

    }
}
