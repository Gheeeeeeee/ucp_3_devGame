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

    private Vector3 lastPlayerPosition;
    private float totalDistance;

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

        lastPlayerPosition = player.position;
        totalDistance = 0f;
        DistanceScore = 0;
        CoinScore = 0;

        UpdateScoreUI();
    }

    private void Update()
    {
        if (player == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        // Hitung jarak horizontal (XZ) saja agar lompatan tidak menambah skor
        Vector3 currentFlat = new Vector3(player.position.x, 0f, player.position.z);
        Vector3 lastFlat = new Vector3(lastPlayerPosition.x, 0f, lastPlayerPosition.z);

        totalDistance += Vector3.Distance(currentFlat, lastFlat);
        lastPlayerPosition = player.position;

        DistanceScore = Mathf.FloorToInt(totalDistance * scoreMultiplier);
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