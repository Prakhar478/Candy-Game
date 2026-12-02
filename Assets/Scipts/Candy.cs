using UnityEngine;
using System.Collections;

public class Candy : MonoBehaviour
{
    public int row;
    public int column;
    public int candyType;

    public void Setup(
        int newRow,
        int newColumn,
        int newType)
    {
        row = newRow;
        column = newColumn;
        candyType = newType;
    }

    public IEnumerator MoveTo(
        Vector3 targetPosition,
        float duration)
    {
        Vector3 startPosition =
            transform.position;

        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;

            float amount =
                time / duration;

            transform.position =
                Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    amount
                );

            yield return null;
        }

        transform.position =
            targetPosition;
    }
}