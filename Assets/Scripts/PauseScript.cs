using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScript : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button restartButton;
    private bool _isPaused = false;

    private void Start()
    {
        resumeButton.onClick.AddListener(RemovePause);
        pauseButton.onClick.AddListener(Pause);
        restartButton.onClick.AddListener(Restart);
    }

    private void RemovePause()
    {
        if (_isPaused)
        {
            _isPaused = false;
            Time.timeScale = 1;
            settingsPanel.SetActive(false);
        }
    }

    private void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_isPaused)
            {
                RemovePause();
            }
            else
            {
                Pause();
            }
        }
    }
    private void Pause()
    {
        if (!_isPaused)
        {
            _isPaused = true;
            Time.timeScale = 0;
            settingsPanel.SetActive(true);
        }
    }
    private void OnDisable()
    {
        resumeButton.onClick.RemoveAllListeners();
        pauseButton.onClick.RemoveAllListeners();
        restartButton.onClick.RemoveAllListeners();
    }
}
