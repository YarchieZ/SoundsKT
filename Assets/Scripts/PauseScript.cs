using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScript : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button restartButton;
    public bool IsPaused {get; private set; }

    private void Start()
    {
        resumeButton.onClick.AddListener(RemovePause);
        pauseButton.onClick.AddListener(Pause);
        restartButton.onClick.AddListener(Restart);
    }

    private void RemovePause()
    {
        if (IsPaused)
        {
            IsPaused = false;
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
            if (IsPaused)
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
        if (!IsPaused)
        {
            IsPaused = true;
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
