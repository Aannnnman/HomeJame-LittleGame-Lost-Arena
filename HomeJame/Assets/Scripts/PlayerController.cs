using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("GeneralComponents")]
    [SerializeField] private Health _health;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _shield;
    [SerializeField] private GameObject _sword;
    [SerializeField] private GameObject _punch;

    [Header("MoveSettings")]
    [SerializeField] private float _moveSpeed;

    [Header("AttackSettings")]
    [SerializeField] private float _attackDuration;
    [SerializeField] private int _rotationOffset;

    [Header("DeathSettings")]
    [SerializeField] private GameObject _deathParticles;

    private Vector2 _movement;
    private bool _canAttack = true;
    private bool _canBlock = true;
    private bool _haveASword = true;
    private bool _haveAShield = true;
    private float _originSpeed;

    private void Awake()
    {
        _originSpeed = _moveSpeed;
        _health.OnHealthZero += Die;
    }

    private void OnDestroy()
    {
        _health.OnHealthZero -= Die;
    }

    private void Update()
    {
        _movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (_health.GetHealth() >= 3)
        {
            _haveASword = true;
            _haveAShield = true;
            _moveSpeed = _originSpeed;
        }
        else if (_health.GetHealth() == 2)
        {
            _haveASword = false;
            _haveAShield = true;
            _moveSpeed = _originSpeed;
        }
        else
        {
            _haveASword = false;
            _haveAShield = false;
            _moveSpeed = 6.2f;
        }

        if (Input.GetKeyDown(KeyCode.Mouse0) && _canAttack && _canBlock)
        {
            StartAttack(_haveASword ? _sword : _punch);
            StartCoroutine(AttackEnd(_haveASword ? _sword : _punch));
        }

        _shield.SetActive(Input.GetKey(KeyCode.Mouse1) && _canBlock && _haveAShield && _canAttack);
    }

    private void FixedUpdate()
    {
        _rigidbody.MovePosition(_rigidbody.position + _movement * _moveSpeed * Time.fixedDeltaTime);
    }

    private void StartAttack(GameObject weapon)
    {
        weapon.SetActive(true);
        Vector3 mousePosition = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position).normalized;

        float rotationZ = Mathf.Atan2(mousePosition.y, mousePosition.x) * Mathf.Rad2Deg;
        weapon.transform.rotation = Quaternion.Euler(mousePosition.x, mousePosition.y, rotationZ + _rotationOffset);
    }

    private IEnumerator AttackEnd(GameObject weapon)
    {
        _canAttack = false;

        yield return new WaitForSeconds(_attackDuration);
        weapon.SetActive(false);
        _canAttack = true;
    }

    private void Die()
    {
        Instantiate(_deathParticles, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
