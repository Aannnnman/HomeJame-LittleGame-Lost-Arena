using UnityEngine;

public class RotateToObjectOrMouse : MonoBehaviour
{
    [SerializeField] private Transform _rotateToWhat;
    [SerializeField] private float _rotationOffset;
    [SerializeField] private bool _isRotateToMouse;

    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;

        if (_rotateToWhat == null)
        {
            _rotateToWhat = FindAnyObjectByType<Player>().transform;
        }
    }

    private void FixedUpdate()
    {
        Vector2 direction;

        if (_isRotateToMouse)
        {
            Vector2 mouseWorldPos = _camera.ScreenToWorldPoint(Input.mousePosition);
            direction = mouseWorldPos - (Vector2)transform.position;
        }
        else
        {
            direction = (Vector2)_rotateToWhat.position - (Vector2)transform.position;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + _rotationOffset);
    }
}
