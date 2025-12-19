using System;
using System.Collections;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public event Action OnBossDeath;
    [SerializeField] private GameObject _deathParticles;

    [Header("Movement")]
    [SerializeField] private float _speed = 1.4f;
    [SerializeField] private float _attackDistance = 1.6f;

    [Header("Attack")]
    [SerializeField] private float _attackDuration = 0.5f;
    [SerializeField] private float _attackCooldown = 1.5f;
    [SerializeField] private float _speedAttack = 0.4f;
    [SerializeField] private float _rotationOffset = -90f;
    [SerializeField] private AttackHitBox _attackHitBox;
    [SerializeField] private GameObject _sword;

    private Transform _player;
    private Animator _swordAnimator;
    private Rigidbody2D _rigidbody;
    private Health _health;

    enum EnemyState
    {
        Chase,
        Attack,
        Cooldown
    }

    private EnemyState _state = EnemyState.Chase;

    private void Start()
    {
        if (_player == null)
            _player = FindObjectOfType<Player>().transform;

        _sword.SetActive(false);

        _swordAnimator = _sword.GetComponent<Animator>();
        _swordAnimator.speed = _speedAttack;

        _rigidbody = GetComponent<Rigidbody2D>();

        _health = GetComponent<Health>();

        _health.OnHealthZero += BossDeath;
    }

    private void OnDestroy()
    {
        _health.OnHealthZero += BossDeath;
    }

    private void Update()
    {
        switch (_state)
        {
            case EnemyState.Chase:
                ChasePlayer();
                break;

            case EnemyState.Attack:
                break;

            case EnemyState.Cooldown:
                break;
        }
    }

    private void ChasePlayer()
    {
        float distance = Vector2.Distance(transform.position, _player.position);

        if (distance <= _attackDistance)
        {
            _rigidbody.velocity = Vector2.zero;
            StartCoroutine(Attack());
            return;
        }

        Vector2 direction = (_player.position - transform.position).normalized;

        _rigidbody.velocity = direction * _speed;
    }

    private IEnumerator Attack()
    {
        _state = EnemyState.Attack;
        Vector2 attackDirection = (Vector2)_player.transform.position - (Vector2)transform.position;
        float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
        _sword.transform.parent.rotation = Quaternion.Euler(0f, 0f, angle + _rotationOffset);

        _attackHitBox.StartAttack();
        _sword.SetActive(true);

        yield return new WaitForSeconds(_attackDuration);
        _sword.SetActive(false);
        _state = EnemyState.Cooldown;

        yield return new WaitForSeconds(_attackCooldown);
        _state = EnemyState.Chase;
    }

    private void BossDeath()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Collider2D collider = GetComponent<Collider2D>();

        spriteRenderer.enabled = false;
        collider.enabled = false;
        Instantiate(_deathParticles, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
