using UnityEngine;

public class CharacterDirection : MonoBehaviour
{
    private bool _isRightDirection = true;

    public void SetDirection(Vector2 direction)
    {
        if (direction.x == 0)
            return;

        bool isRight = direction.x > 0;

        if (isRight != _isRightDirection)
        {
            _isRightDirection = isRight;
            UpdataRotation();
        }
    }

    private void UpdataRotation()
    {
        float right = 0f;
        float left = 180f;

        float angleY = _isRightDirection ? right : left;

        transform.rotation = Quaternion.Euler(0f, angleY, 0f);
    }
}
