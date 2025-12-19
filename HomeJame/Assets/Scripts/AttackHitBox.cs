using UnityEngine;

public class AttackHitBox : MonoBehaviour
{
    [SerializeField] private CameraShake _cameraShake;
    [SerializeField] private LayerMask _whatCanToHit;
    [SerializeField] private float _hitDamage;
    [SerializeField] private float _shakeDuration;
    [SerializeField] private float _shakeMagnitude;
    [SerializeField] private GameObject _hitEffects;

    private bool _attackBlocked = false;

    private void Awake()
    {
        if (_cameraShake == null)
            _cameraShake = FindAnyObjectByType<CameraShake>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        int layer = collision.gameObject.layer;

        if (layer == LayerMask.NameToLayer("Shield"))
        {
            _attackBlocked = true;
            _cameraShake.ShakeCamera(_shakeDuration, _shakeMagnitude);
            SpawnHitEffects(transform);
            return;
        }

        if (_attackBlocked)
            return;

        if (((1 << layer) & _whatCanToHit) != 0)
        {
            Health objectWithHealth = collision.GetComponent<Health>();
            if (objectWithHealth != null)
            {
                _cameraShake.ShakeCamera(_shakeDuration, _shakeMagnitude);
                objectWithHealth.TakeDamage(_hitDamage);
                SpawnHitEffects(transform);
            }
        }
    }

    private void SpawnHitEffects(Transform spawnPoint)
    {
        if (_hitEffects != null)
        {
            Instantiate(_hitEffects, spawnPoint.position, spawnPoint.rotation);
        }
    }

    public void StartAttack()
    {
        _attackBlocked = false;
    }
}
