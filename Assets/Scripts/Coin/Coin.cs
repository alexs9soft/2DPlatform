using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class Coin : MonoBehaviour, ICollisionType
{
    private Rigidbody2D _rigidbody;
    private Animator _animator;

    public event Action<Coin> Collected;

    public CollisionType Type => CollisionType.Coin;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Collect()
    {
        Collected?.Invoke(this);
    }

    public void Initialize(Vector2 position)
    {
        transform.position = position;

        _animator.enabled = true;
    }

    public void SetDefaultSettings()
    {
        _rigidbody.linearVelocity = Vector2.zero;

        _animator.enabled = false;
    }
}
