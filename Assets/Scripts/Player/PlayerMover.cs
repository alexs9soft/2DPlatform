using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(InputReader), typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private float _rayLength = 0.5f;

    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private Transform _groundCheck;

    private Rigidbody2D _rigidbody;
    private InputReader _inputReader;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    private bool _isGrounded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputReader = GetComponent<InputReader>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        CheckGround();
        _animator.SetBool("IsGrounded", _isGrounded);
    }

    private void OnEnable()
    {
        _inputReader.Move += Move;
        _inputReader.Jump += Jump;
    }

    private void OnDisable()
    {
        _inputReader.Move -= Move;
        _inputReader.Jump -= Jump;
    }

    private void CheckGround()
    {
        RaycastHit2D hit = Physics2D.Raycast(_groundCheck.position, Vector2.down, _rayLength, _groundLayer);

        _isGrounded = hit.collider != null;
    }

    private void Move(float direction)
    {
        _rigidbody.linearVelocity = new Vector2(direction * _moveSpeed, _rigidbody.linearVelocity.y);

        if (Mathf.Abs(direction) > 0.01f)
        {
            if (_spriteRenderer != null)
                _spriteRenderer.flipX = direction < 0;
        }

        _animator.SetFloat("Speed", Mathf.Abs(direction));
    }

    private void Jump()
    {
        if (_isGrounded)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
            _animator.SetTrigger("Jump");
        }
    }
}