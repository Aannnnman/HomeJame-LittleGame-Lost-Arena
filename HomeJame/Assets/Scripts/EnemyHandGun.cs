using System.Collections;
using UnityEngine;

public class EnemyHandGun : MonoBehaviour
{
    [SerializeField] private float _shootForce;
    [SerializeField] private float _timeBetweenShots = 0.2f;
    [SerializeField] private float _cooldown = 0.5f;
    [SerializeField] private int _rotationOffset;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private GameObject _fireEffect;
    [SerializeField] private AudioSource _onFireSound;

    private bool _isShooting;
    private Player _player;

    private const int MAX_BULLETS = 3;
    private int _currentBullets;

    private void Awake()
    {
        _player = FindAnyObjectByType<Player>();
        _currentBullets = MAX_BULLETS;

        _fireEffect.SetActive(true);
    }

    private void Update()
    {
        if (!_isShooting)
            StartCoroutine(ShootBurst());
    }

    private IEnumerator ShootBurst()
    {
        _isShooting = true;

        while (_currentBullets > 0)
        {
            ShootOnce();
            yield return new WaitForSeconds(_timeBetweenShots);
        }

        _fireEffect.SetActive(false);

        yield return new WaitForSeconds(_cooldown);

        _currentBullets = MAX_BULLETS;
        _fireEffect.SetActive(true);

        _isShooting = false;
    }

    private void ShootOnce()
    {
        _currentBullets--;

        GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, _firePoint.rotation);
        _onFireSound.Play();
        Rigidbody2D bulletRigidbody = bullet.GetComponent<Rigidbody2D>();

        Vector2 direction = (_player.transform.position - _firePoint.position).normalized;
        bulletRigidbody.AddForce(direction * _shootForce, ForceMode2D.Impulse);
    }
}
