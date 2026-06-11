using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private float _direction;

    public event Action<float> Move;
    public event Action Jump;

    private void Update()
    {
        const string CommandMove = "Horizontal";
        const string CommandJump = "Jump";

        _direction = Input.GetAxis(CommandMove);

        Move?.Invoke(_direction);

        if (Input.GetButtonDown(CommandJump))
            Jump?.Invoke();
    }
}
