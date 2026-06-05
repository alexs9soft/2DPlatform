using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyMover : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(Vector2 targetPosition, float speed)
    {
        Vector2 currentPosition = transform.position;
        Vector2 newPos = Vector2.MoveTowards(currentPosition, targetPosition, speed * Time.deltaTime);
        transform.position = newPos;

        FaceTarget(targetPosition);
    }

    public void FaceTarget(Vector2 targetPosition)
    {
         _spriteRenderer.flipX = targetPosition.x < transform.position.x;
    }
}

