using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] float _followSpeed;
    [SerializeField] private Rigidbody2D _rigidbody;

    private Transform _followTarget;

    private void Start()
    {
        if (_followTarget == null)
            _followTarget = FindAnyObjectByType<Player>().transform;
    }

    private void FixedUpdate()
    {
        if (!_followTarget)
            return;

        Vector2 direction = (_followTarget.position - transform.position).normalized;
        _rigidbody.velocity = direction * _followSpeed;
    }
}
