using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    [Header("Referensi UI")]
    [SerializeField] private TMP_Text totalScoreText;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private LeaderboardUI leaderboardUI;

    [Header("Opsional")]
    [SerializeField] private TMP_Text playerNameText;

    private void Start()
    {
        int finalScore = GameSessionManager.Instance != null ? GameSessionManager.Instance.FinalScore : 0;
        string playerName = (GameSessionManager.Instance != null && GameSessionManager.Instance.HasPlayerName)
            ? GameSessionManager.Instance.PlayerName
            : "Player";

        if (totalScoreText != null)
        {
            totalScoreText.text = "Total Score : " + finalScore;
        }

        if (playerNameText != null)
        {
            playerNameText.text = playerName;
        }

        if (playAgainButton != null)
        {
            playAgainButton.onClick.AddListener(OnPlayAgainClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        if (leaderboardUI != null)
        {
            leaderboardUI.RefreshLeaderboard();
        }
    }

    private void OnDestroy()
    {
        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveListener(OnPlayAgainClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }
    }

    public void OnPlayAgainClicked()
    {
        if (GameSessionManager.Instance != null)
        {
            GameSessionManager.Instance.ResetRunData();
        }

        if (SceneController.Instance != null)
        {
            SceneController.Instance.LoadGameplay();
        }
        else
        {
            SceneManager.LoadScene("Gameplay");
        }
    }

    public void OnMainMenuClicked()
    {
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