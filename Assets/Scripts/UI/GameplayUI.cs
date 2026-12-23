using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    [Header("Alur Game Over -> Result")]
    [SerializeField] private float delayBeforeResult = 1.5f;

    [Header("Opsional - Pause UI (boleh dikosongkan)")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button backToMenuButton;

    private bool hasHandledGameOver;
    private bool isPaused;

    private void Start()
    {
        Time.timeScale = 1f;
        hasHandledGameOver = false;
        isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseButton != null) pauseButton.onClick.AddListener(PauseGame);
        if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
        if (backToMenuButton != null) backToMenuButton.onClick.AddListener(BackToMainMenu);
    }

    private void OnDestroy()
    {
        if (pauseButton != null) pauseButton.onClick.RemoveListener(PauseGame);
        if (resumeButton != null) resumeButton.onClick.RemoveListener(ResumeGame);
        if (backToMenuButton != null) backToMenuButton.onClick.RemoveListener(BackToMainMenu);
    }

    private void Update()
    {
        if (!hasHandledGameOver && GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            hasHandledGameOver = true;
            StartCoroutine(HandleGameOverRoutine());
        }
    }

    private IEnumerator HandleGameOverRoutine()
    {
        int finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0;
        string playerName = (GameSessionManager.Instance != null && GameSessionManager.Instance.HasPlayerName)
            ? GameSessionManager.Instance.PlayerName
            : "Player";

        if (GameSessionManager.Instance != null)
        {
            GameSessionManager.Instance.SetFinalScore(finalScore);
        }

        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.AddScore(playerName, finalScore);
        }

        yield return new WaitForSeconds(delayBeforeResult);

        Time.timeScale = 1f;
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadResult();
        }
        else
        {
            SceneManager.LoadScene("Result");
        }
    }

    public void PauseGame()
    {
        if (hasHandledGameOver || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadMainMenu();
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}