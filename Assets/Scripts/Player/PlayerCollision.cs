using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public static event Action<GameObject> CollisionCoin;
    public static event Action<GameObject> CollisionEnemy;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ActiveCollision(collision.gameObject);
    }

    private void ActiveCollision(GameObject anyObject)
    {
        if (anyObject.TryGetComponent<ICollisionType>(out var collisionType))
        {
            switch (collisionType.Type)
            {
                case CollisionType.Coin:
                    CollisionCoin?.Invoke(anyObject);
                    break;
                case CollisionType.Enemy:
                    CollisionEnemy?.Invoke(anyObject);
                    break;
                default:
                    break;
            }
        }
    }
}
