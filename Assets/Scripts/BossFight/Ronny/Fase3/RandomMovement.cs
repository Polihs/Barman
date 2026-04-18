using System.Collections;
using UnityEngine;

public class RandomMovement : MonoBehaviour
{
    public Vector2 areaMin; // Coordinate minime dell'area
    public Vector2 areaMax; // Coordinate massime dell'area
    public float moveInterval = 2f; // Intervallo di tempo tra i movimenti
    public float stopDuration = 1f; // Durata della pausa
    public float scaleFactor = 1.5f; // Fattore di ingrandimento
    public float moveSpeed = 2f; // Velocità di movimento

    private Vector3 originalScale;
    private bool isMoving = true;
    private Vector3 targetPosition;

    public void AttaccoFase3()
    {
        originalScale = transform.localScale;
        StartCoroutine(MoveRandomly());
    }

    IEnumerator MoveRandomly()
    {
        while (true)
        {
            if (isMoving)
            {
                targetPosition = new Vector3(
                    Random.Range(areaMin.x, areaMax.x),
                    Random.Range(areaMin.y, areaMax.y),
                    transform.position.z
                );

                float elapsedTime = 0f;
                Vector3 startingPosition = transform.position;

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
                StartCoroutine(ScaleObject());
                yield return new WaitForSeconds(stopDuration);
                isMoving = true;
            }
        }
    }

    IEnumerator ScaleObject()
    {
        transform.localScale = originalScale * scaleFactor;
        yield return new WaitForSeconds(stopDuration / 2);
        transform.localScale = originalScale;
    }
}
