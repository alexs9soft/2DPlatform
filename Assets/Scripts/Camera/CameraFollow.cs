using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private float _deadZoneRadius;
    [SerializeField] private float _smoothSpeed;

    private Vector3 _targetPosition;

    private void Start()
    {
        _targetPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (_player == null)
            return;

        Vector3 cameraPosition = transform.position;
        Vector3 playerPosition = _player.position;

        playerPosition.z = cameraPosition.z;

        if (cameraPosition.IsEnoughClose(playerPosition, _deadZoneRadius) == false)
        {
            Vector3 direction = (playerPosition - cameraPosition).normalized;
            _targetPosition = playerPosition - direction * _deadZoneRadius;
        }

        transform.position = Vector3.Lerp(transform.position, _targetPosition, _smoothSpeed * Time.deltaTime);
    }
}