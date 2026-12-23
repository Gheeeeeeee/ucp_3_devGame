using UnityEngine;

public class GameSessionManager : MonoBehaviour
{
    public static GameSessionManager Instance { get; private set; }

    public string PlayerName { get; private set; } = "";
    public int FinalScore { get; private set; } = 0;

    public bool HasPlayerName => !string.IsNullOrWhiteSpace(PlayerName);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetPlayerName(string playerName)
    {
        PlayerName = string.IsNullOrWhiteSpace(playerName) ? "" : playerName.Trim();
    }

    public void SetFinalScore(int score)
    {
        FinalScore = Mathf.Max(0, score);
    }

    // Dipakai saat Play Again: skor run di-reset, nama pemain tetap dipertahankan
    public void ResetRunData()
    {
        FinalScore = 0;
    }

    public void ClearSession()
    {
        PlayerName = "";
        FinalScore = 0;
    }
}