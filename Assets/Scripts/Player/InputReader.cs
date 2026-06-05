using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private float _direction;

    public event Action<float> Move;
    public event Action Jump;

    private void Update()
    {
        _direction = Input.GetAxis("Horizontal");

        Move?.Invoke(_direction);

        if (Input.GetButtonDown("Jump"))
            Jump?.Invoke();
    }
}