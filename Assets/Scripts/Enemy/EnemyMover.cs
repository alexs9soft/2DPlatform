using UnityEngine;

[RequireComponent (typeof(EnemyAnimation))]
public class EnemyMover : MonoBehaviour
{
    private EnemyAnimation _animation;

    private void Awake()
    {
        _animation = GetComponent<EnemyAnimation>();
    }

    public void Move(Vector2 targetPosition, float speed)
    {
        Vector2 currentPosition = transform.position;
        Vector2 newPos = Vector2.MoveTowards(currentPosition, targetPosition, speed * Time.deltaTime);
        transform.position = newPos;

        _animation.SetSpeed(speed);
    }
}