using UnityEngine;

[RequireComponent (typeof(Collider2D))]
public class GroundChecker : MonoBehaviour
{
    [SerializeField] private float _checkDistance = 0.1f;
    [SerializeField] private float _checkOffset = 0.05f;
    [SerializeField] private LayerMask _groundLayer;

    private Collider2D _collider;

    public bool IsGrounded {  get; private set; }

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        VerifyGround();
    }

    private void VerifyGround()
    {
        Bounds bounds = _collider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + _checkOffset);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, _checkDistance, _groundLayer);
        IsGrounded = hit.collider != null;
    }
}