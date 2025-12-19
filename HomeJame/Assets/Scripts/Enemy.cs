using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _healthScore;
    [SerializeField] private GameObject _deathParticles;
    [SerializeField] private Health _health;

    private void OnEnable()
    {
        _health.OnHealthZero += Die;
    }

    private void OnDisable()
    {
        _health.OnHealthZero -= Die;
    }

    private void Die()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Collider2D collider = GetComponent<Collider2D>();

        spriteRenderer.enabled = false;
        collider.enabled = false;
        Instantiate(_deathParticles, transform.position, transform.rotation);
        Instantiate(_healthScore, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
