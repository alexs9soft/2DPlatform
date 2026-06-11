using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string _commandMove = "Horizontal";
    private const string _commandJump = "Jump";

    private float _direction;

    public event Action<float> Move;
    public event Action Jump;

    private void Update()
    {
        _direction = Input.GetAxis(_commandMove);

        Move?.Invoke(_direction);

        if (Input.GetButtonDown(_commandJump))
            Jump?.Invoke();
    }
}
