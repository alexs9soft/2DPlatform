using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    public void Move(Vector2 targetPosition, float speed)
    {
        Vector2 currentPosition = transform.position;
        Vector2 newPos = Vector2.MoveTowards(currentPosition, targetPosition, speed * Time.deltaTime);
        transform.position = newPos;
    }
}