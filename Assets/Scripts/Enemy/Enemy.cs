using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(EnemyMover), typeof(EnemyAnimation))]
[RequireComponent(typeof(CharacterDirection), typeof(CapsuleCollider2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _distance = 0.1f;

    private Rigidbody2D _rigidbody;
    private EnemyMover _mover;
    private CharacterDirection _direction;
    private EnemyAnimation _animation;

    private Vector2 _spawnPosition;
    private Vector2 _patrolPosition;
    private Vector3 _currentTarget;

    private bool _isMovingPatrol = true;

    public event Action<Enemy> Dead;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _mover = GetComponent<EnemyMover>();
        _animation = GetComponent<EnemyAnimation>();
        _direction = GetComponent<CharacterDirection>();

        _rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        _mover.Move(_currentTarget, _speed);
        Patrol();
    }

    private void Patrol()
    {
        Vector3 toTarget = _currentTarget - transform.position;

        if (toTarget.IsEnoughClose(Vector3.zero, _distance))
        {
            SwitchTarget();
        }

        Vector2 direction = toTarget.normalized;
        _direction.SetDirection(direction);

    }

    private void SwitchTarget()
    {
        _isMovingPatrol = !_isMovingPatrol;
        _currentTarget = _isMovingPatrol ? _patrolPosition : _spawnPosition;
    }

    public void Destroy()
    {
        Dead?.Invoke(this);
    }

    public void Initialize(Vector2 position, Vector2 targetPosition)
    {
        _spawnPosition = position;
        _patrolPosition = targetPosition;
        transform.position = position;

        _currentTarget = targetPosition;
        Vector2 initialDirection = (targetPosition - position).normalized;
        _direction.SetDirection(initialDirection);
    }

    public void SetDefaultSettings()
    {
        transform.position = Vector2.zero;
        _rigidbody.linearVelocity = Vector2.zero;
        _animation.enabled = false;
    }
}
