using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Referensi")]
    [SerializeField] private Transform player;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Pengaturan Skor")]
    [SerializeField] private float scoreMultiplier = 1f; // 1 meter = 1 poin

    public int DistanceScore { get; private set; }
    public int CoinScore { get; private set; }
    public int CurrentScore => DistanceScore + CoinScore;

    private float startZ;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (player == null)
        {
            Debug.LogWarning("ScoreManager: Referensi Player belum diisi di Inspector!");
            return;
        }

        // Simpan posisi Z awal player untuk menghitung jarak tempuh
        startZ = player.position.z;
        DistanceScore = 0;
        CoinScore = 0;

        UpdateScoreUI();
    }

    private void Update()
    {
        // Berhenti menambah skor saat Game Over atau jika player belum diatur
        if (player == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        float distanceTraveled = Mathf.Max(0f, player.position.z - startZ);
        DistanceScore = Mathf.FloorToInt(distanceTraveled * scoreMultiplier);

        UpdateScoreUI();
    }

    // Disiapkan untuk dipanggil oleh CoinController nanti
    public void AddCoinScore(int amount)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        CoinScore += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + CurrentScore;
        }
    }
}