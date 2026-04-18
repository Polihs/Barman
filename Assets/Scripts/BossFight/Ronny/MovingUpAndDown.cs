using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MovingUpAndDown : MonoBehaviour
{
    [SerializeField] GameObject Ronny;
    [SerializeField] float y1;//inizio
    [SerializeField] float y2;//fine
    [SerializeField] float speed;

    private Transform position;

    private void Start()
    {
        position = GetComponent<Transform>();
    }

    private void Update()
    {
        float move = Mathf.Lerp(y1, y2, Mathf.PingPong(Time.time * speed, 1));
        Ronny.transform.position = new Vector3(Ronny.transform.position.x, move, 0);
    }
}
