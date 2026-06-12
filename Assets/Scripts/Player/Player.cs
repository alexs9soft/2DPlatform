using UnityEngine;

[RequireComponent(typeof(PlayerMover), typeof(PlayerJumper), typeof(CharacterDirection))]
public class Player : MonoBehaviour
{
    [SerializeField] private PlayerCollision _collision;

    private PlayerMover _mover;
    private PlayerJumper _jumper;
    private CharacterDirection _direction;
    private InputReader _inputReader;

    private void Awake()
    {
        _mover = GetComponent<PlayerMover>();
        _jumper = GetComponent<PlayerJumper>();
        _direction = GetComponent<CharacterDirection>();
        _inputReader = GetComponent<InputReader>();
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

    private void Move(float direction)
    {
        Vector2 moveDirection = new Vector2(direction, 0f);

        _mover.Move(direction);
        _direction.SetDirection(moveDirection);
    }

    private void Jump()
    {
        _jumper.Jump();
    }
}
