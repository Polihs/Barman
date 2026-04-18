using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletRing : MonoBehaviour
{
    public float life = 3;
    private void Awake()
    {
        Destroy(gameObject, life);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Destroy(collision.gameObject);
        if (collision.gameObject.tag != "bullet" && collision.gameObject.tag != "PozioneCattiva")
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "bullet" && collision.gameObject.tag != "PozioneCattiva")
            Destroy(gameObject);
    }
}
