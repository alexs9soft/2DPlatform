using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(InputReader), typeof(PlayerAnimation))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;

    private InputReader _inputReader;
    private Rigidbody2D _rigidbody;
    private PlayerAnimation _animation;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputReader = GetComponent<InputReader>();
        _animation = GetComponent<PlayerAnimation>();

        _rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void OnEnable()
    {
        _inputReader.Move += Move;
    }

    private void OnDisable()
    {
        _inputReader.Move -= Move;
    }

    public void Move(float direction)
    {
        _rigidbody.linearVelocity = new Vector2(direction * _moveSpeed, _rigidbody.linearVelocity.y);

        _animation.SetSpeed(Mathf.Abs(direction));
    }
}
