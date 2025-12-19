using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public event Action OnAddHealth;
    public event Action OnTakeDamage;
    public event Action OnHealthZero;

    [SerializeField] private float _health;
    [SerializeField] private AudioSource _onTakeDamageSound;
    [SerializeField] private AudioSource _onAddHealthSound;

    public void TakeDamage(float damage)
    {
        _health -= damage;

        if (_health <= 0f)
        {
            OnHealthZero?.Invoke();
            return;
        }

        _onTakeDamageSound.Play();
        OnTakeDamage?.Invoke();
    }

    public void AddHealth(float healthCount)
    {
        _health += healthCount;
        _onAddHealthSound.Play();
        OnAddHealth?.Invoke();
    }

    public float GetHealth()
    {
        return _health;
    }
}
