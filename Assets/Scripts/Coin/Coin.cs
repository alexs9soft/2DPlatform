using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class Coin : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    private Animator _animator;

    public event Action<Coin> DestroyCoin;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player _))
        {
            DestroyCoin?.Invoke(this);
        }
    }

    public void Initialize(Vector2 position)
    {
        transform.position = position;

        _animator.enabled = true;
    }

    public void SetDefaultSettings()
    {
        transform.position = Vector2.zero;

        _rigidbody.linearVelocity = Vector2.zero;

        _animator.enabled = false;
    }
}
