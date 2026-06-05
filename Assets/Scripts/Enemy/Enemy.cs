using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(EnemyMover), typeof(Animator))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Rigidbody2D _rigidbody;
    private EnemyMover _mover;
    private Animator _animator;

    private Vector2 _spawnPosition;
    private Vector2 _patrolPosition;
    private Vector2 _currentDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _mover = GetComponent<EnemyMover>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _mover.Move(_currentDirection, _speed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PatrolPiont _))
        {
            _currentDirection = _spawnPosition;
            _mover.FaceTarget(_currentDirection);
        }
        else if (collision.TryGetComponent(out SpawnEnemyPoint _))
        {
            _currentDirection = _patrolPosition;
            _mover.FaceTarget(_currentDirection);
        }
    }

    public void Initialize(Vector2 position, Vector2 targetPosition)
    {
        _spawnPosition = position;
        _patrolPosition = targetPosition;
        transform.position = position;

        _currentDirection = targetPosition;
        _mover.FaceTarget(_currentDirection);
    }

    public void SetDefaultSettings()
    {
        transform.position = Vector2.zero;
        _rigidbody.linearVelocity = Vector2.zero;
        _animator.enabled = false;
    }
}
