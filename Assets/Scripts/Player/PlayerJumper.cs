using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerAnimation), typeof(Collider2D))]
public class PlayerJumper : MonoBehaviour
{
    [SerializeField] private float _jumpForce = 10f;

    [SerializeField] private float _groundCheckDistance = 0.1f;
    [SerializeField] private float _groundCheckOffset = 0.05f;
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rigidboby;
    private PlayerAnimation _animation;
    private Collider2D _collider;

    private bool _isGrounded;

    private void Awake()
    {
        _rigidboby = GetComponent<Rigidbody2D>();
        _animation = GetComponent<PlayerAnimation>();
        _collider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        CheckGround();
        UpdateAnimator();
    }

    private void CheckGround()
    {
        Bounds bounds = _collider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + _groundCheckOffset);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, _groundCheckDistance, _groundLayer);

        _isGrounded = hit.collider != null;
    }

    private void UpdateAnimator()
    {
        _animation.SetGrounded(_isGrounded);
    }

    public void Jump()
    {
        if (_isGrounded)
        {
            _rigidboby.linearVelocity = new Vector2(_rigidboby.linearVelocity.x, _jumpForce);
            _isGrounded = false;

            _animation.TriggerJump();
        }
    }

}