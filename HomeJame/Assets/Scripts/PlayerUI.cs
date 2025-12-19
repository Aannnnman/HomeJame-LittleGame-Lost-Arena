using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Image _swordImage;
    [SerializeField] private Image _shieldImage;
    [SerializeField] private Health _playerHealth;

    private void OnEnable()
    {
        _playerHealth.OnTakeDamage += WeaponsActiveLogic;
        _playerHealth.OnAddHealth += WeaponsActiveLogic;
    }

    private void OnDisable()
    {
        _playerHealth.OnTakeDamage -= WeaponsActiveLogic;
        _playerHealth.OnAddHealth -= WeaponsActiveLogic;
    }

    private void WeaponsActiveLogic()
    {
        if (_playerHealth.GetHealth() >= 3)
        {
            _swordImage.gameObject.SetActive(true);
            _shieldImage.gameObject.SetActive(true);
        }
        else if (_playerHealth.GetHealth() == 2)
        {
            _swordImage.gameObject.SetActive(false);
            _shieldImage.gameObject.SetActive(true);
        }
        else
        {
            _swordImage.gameObject.SetActive(false);
            _shieldImage.gameObject.SetActive(false);
        }
    }
}
