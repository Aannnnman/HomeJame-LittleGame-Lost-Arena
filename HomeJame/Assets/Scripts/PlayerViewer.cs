using System.Collections;
using UnityEngine;

public class PlayerViewer : MonoBehaviour
{
    private Player _player;
    private Health _playerHealth;

    private void Awake()
    {
        _player = FindAnyObjectByType<Player>();
        _playerHealth = _player.GetComponent<Health>();

        _playerHealth.OnHealthZero += () => StartCoroutine(ReturnToGuideRoom());
    }

    private void OnDisable()
    {
        _playerHealth.OnHealthZero -= () => StartCoroutine(ReturnToGuideRoom());
    }

    private IEnumerator ReturnToGuideRoom()
    {
        yield return new WaitForSeconds(3f);

        LevelManager.Instance.LoadLevel("GuideRoom");
    }
}
