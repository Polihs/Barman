using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movingbarman : MonoBehaviour
{
    [SerializeField] GameObject Barman; // Oggetto Barman da muovere
    [SerializeField] float speed = 10f;  // Velocità di movimento

    private Transform barmanTransform;

    // Start is called before the first frame update
    void Start()
    {
        barmanTransform = Barman.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        // Ottieni input immediato senza accelerazione o decelerazione graduale
        float moveX = Input.GetAxisRaw("Horizontal"); // Input sull'asse X
        float moveY = Input.GetAxisRaw("Vertical");   // Input sull'asse Y

        // Calcola il movimento in base alla velocità
        Vector3 movement = new Vector3(moveX, moveY, 0) * speed * Time.deltaTime;

        // Sposta il Barman
        barmanTransform.position += movement;
    }
}
