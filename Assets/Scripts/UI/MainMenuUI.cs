using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Referensi UI")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button playButton;
    [SerializeField] private LeaderboardUI leaderboardUI;

    [Header("Opsional")]
    [SerializeField] private TMP_Text warningText;

    private void Start()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }

        if (nameInputField != null)
        {
            if (GameSessionManager.Instance != null && GameSessionManager.Instance.HasPlayerName)
            {
                nameInputField.text = GameSessionManager.Instance.PlayerName;
            }

            nameInputField.onValueChanged.AddListener(OnNameInputChanged);
            UpdatePlayButtonState(nameInputField.text);
        }
        else
        {
            UpdatePlayButtonState("");
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }

        if (leaderboardUI != null)
        {
            leaderboardUI.RefreshLeaderboard();
        }
    }

    private void OnDestroy()
    {
        if (nameInputField != null)
        {
            nameInputField.onValueChanged.RemoveListener(OnNameInputChanged);
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveListener(OnPlayButtonClicked);
        }
    }

    private void OnNameInputChanged(string value)
    {
        UpdatePlayButtonState(value);

        if (warningText != null && !string.IsNullOrWhiteSpace(value))
        {
            warningText.gameObject.SetActive(false);
        }
    }

    private void UpdatePlayButtonState(string value)
    {
        if (playButton != null)
        {
            playButton.interactable = !string.IsNullOrWhiteSpace(value);
        }
    }

    public void OnPlayButtonClicked()
    {
        string playerName = nameInputField != null ? nameInputField.text.Trim() : "";

        if (string.IsNullOrEmpty(playerName))
        {
            if (warningText != null)
            {
                warningText.gameObject.SetActive(true);
                warningText.text = "Nama harus diisi sebelum bermain!";
            }
            return;
        }

        if (GameSessionManager.Instance != null)
        {
            GameSessionManager.Instance.SetPlayerName(playerName);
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
}