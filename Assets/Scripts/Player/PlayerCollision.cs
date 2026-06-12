using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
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
                    anyObject.GetComponent<Coin>().Collect();
                    break;
                case CollisionType.Enemy:
                    anyObject.GetComponent<Enemy>().Destroy();
                    break;
                default:
                    break;
            }
        }
    }
}
