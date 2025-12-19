using System.Collections;
using TMPro;
using UnityEngine;

[System.Serializable]
public class EnemyWave
{
    public string WaveName;
    public GameObject[] EnemyPrefabs;
    public int[] EnemyCounts;
    public float SpawnInterval = 1f;

    [Header("Wave Timing")]
    public float DelayBeforeWave = 2f;

}

public class WaveManager : MonoBehaviour
{
    [Header("Waves Configuration")]
    [SerializeField] EnemyWave[] _waves;
    [SerializeField] Transform[] _spawnPoints;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _waveText;
    [SerializeField] private GameObject _waveTextPanel;

    [Header("Spawn Warning")]
    [SerializeField] private GameObject _spawnWarningParticles;
    [SerializeField] private float _spawnWarningTime = 1f;

    private int _currentWaveIndex = 0;
    private int _enemiesAlive = 0;

    public bool AllWavesFinished => _currentWaveIndex >= _waves.Length;

    private void Start()
    {
        if (_waveTextPanel != null)
            _waveTextPanel.SetActive(false);

        StartCoroutine(StartWave(_currentWaveIndex));
    }

    private IEnumerator StartWave(int waveIndex)
    {
        if (waveIndex >= _waves.Length)
        {
            StartCoroutine(ShowFinalMessage());
            yield break;
        }

        EnemyWave wave = _waves[waveIndex];

        if (_waveTextPanel != null)
            _waveTextPanel.SetActive(true);

        if (_waveText != null)
            _waveText.text = wave.WaveName;

        yield return new WaitForSeconds(wave.DelayBeforeWave);

        if (_waveTextPanel != null)
            _waveTextPanel.SetActive(false);

        for (int i = 0; i < wave.EnemyPrefabs.Length; i++)
        {
            for (int j = 0; j < wave.EnemyCounts[i]; j++)
            {
                _enemiesAlive++;
                StartCoroutine(SpawnEnemyWithWarning(wave.EnemyPrefabs[i]));
                yield return new WaitForSeconds(wave.SpawnInterval);
            }
        }

        yield return new WaitUntil(() => _enemiesAlive <= 0);

        _currentWaveIndex++;
        StartCoroutine(StartWave(_currentWaveIndex));
    }

    private IEnumerator SpawnEnemyWithWarning(GameObject enemyPrefab)
    {
        if (_spawnPoints.Length == 0) yield break;

        Transform spawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Length)];

        if (_spawnWarningParticles != null)
        {
            GameObject warning = Instantiate(
                _spawnWarningParticles,
                spawnPoint.position,
                Quaternion.identity
            );

            Destroy(warning, _spawnWarningTime);
        }

        yield return new WaitForSeconds(_spawnWarningTime);

        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

        Health enemyHealth = enemy.GetComponent<Health>();
        if (enemyHealth != null)
        {
            enemyHealth.OnHealthZero += EnemyDied;
        }
    }

    private void EnemyDied()
    {
        _enemiesAlive = Mathf.Max(0, _enemiesAlive - 1);
    }

    private IEnumerator ShowFinalMessage()
    {
        if (_waveTextPanel != null)
            _waveTextPanel.SetActive(true);

        if (_waveText != null)
        {
            _waveText.text = "Congrulations! You Are Champion!";

            yield return new WaitForSeconds(6f);
            LevelManager.Instance.LoadLevel("GuideRoom");
        }
    }
}
