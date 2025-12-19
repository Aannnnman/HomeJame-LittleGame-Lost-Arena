using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private Button _returnToGameButton;
    [SerializeField] private Button _exitFromGameButton;
    [SerializeField] private GameObject _pausePanel;

    private bool _isPaused = false;

    private void OnEnable()
    {
        _returnToGameButton.onClick.AddListener(ResumeGame);
        _exitFromGameButton.onClick.AddListener(QuitGame);
    }

    private void OnDisable()
    {
        _returnToGameButton.onClick.RemoveAllListeners();
        _exitFromGameButton.onClick.RemoveAllListeners();
    }

    private void Start()
    {
        _pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        _isPaused = !_isPaused;
        _pausePanel.SetActive(_isPaused);

        if (_isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void ResumeGame()
    {
        _isPaused = false;
        _pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
