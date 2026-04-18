using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallLife : MonoBehaviour
{
    [SerializeField] float ballLife;

    private float vita;
    private SpriteRenderer ball;


    private void Start()
    {
        vita = ballLife;
        ball = GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "bullet")
        {
            vita -= 5f;
            Traparente();
        }
    }
    private void Update()
    {
        if (vita <= 0)
        {
            gameObject.SetActive(false);
        }
    }
    void Traparente()
    {
        // Ottieni il colore corrente del SpriteRenderer
        Color color = ball.color;

        // Modifica il valore alpha del colore
        color.a = Mathf.Clamp(.5f, 0f, 1f); // Assicurati che il valore sia compreso tra 0 (completamente trasparente) e 1 (completamente opaco)

        // Imposta il colore modificato
        ball.color = color;
        Invoke("nonTrasparente", .1f);
    }
    void nonTrasparente()
    {
        // Ottieni il colore corrente del SpriteRenderer
        Color color = ball.color;

        // Modifica il valore alpha del colore
        color.a = Mathf.Clamp(1f, 0f, 1f); // Assicurati che il valore sia compreso tra 0 (completamente trasparente) e 1 (completamente opaco)

        // Imposta il colore modificato
        ball.color = color;
    }
}
