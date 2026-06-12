using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerAnimation), typeof(GroundChecker))]
public class PlayerJumper : MonoBehaviour
{
    [SerializeField] private float _jumpForce = 10f;

    private Rigidbody2D _rigidboby;
    private PlayerAnimation _animation;
    private GroundChecker _groundChecker;

    private void Awake()
    {
        _rigidboby = GetComponent<Rigidbody2D>();
        _animation = GetComponent<PlayerAnimation>();
        _groundChecker = GetComponent<GroundChecker>();
    }

    private void Update()
    {
        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        _animation.SetGrounded(_groundChecker.IsGrounded);
    }

    public void Jump()
    {
        if (_groundChecker.IsGrounded)
        {
            _rigidboby.linearVelocity = new Vector2(_rigidboby.linearVelocity.x, _jumpForce);

            _animation.TriggerJump();
        }
    }
}