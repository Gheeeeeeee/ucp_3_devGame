using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
}

[Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    [Header("Pengaturan Penyimpanan")]
    [SerializeField] private string fileName = "leaderboard.json";
    [SerializeField] private int maxEntries = 5;

    private LeaderboardData leaderboardData = new LeaderboardData();
    private string SaveFilePath => Path.Combine(Application.persistentDataPath, fileName);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadLeaderboard();
    }

    public void AddScore(string playerName, int score)
    {
        string cleanName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
        int cleanScore = Mathf.Max(0, score);

        leaderboardData.entries.Add(new LeaderboardEntry
        {
            playerName = cleanName,
            score = cleanScore
        });

        // Urutkan dari skor tertinggi ke terendah
        leaderboardData.entries.Sort((a, b) => b.score.CompareTo(a.score));

        if (leaderboardData.entries.Count > maxEntries)
        {
            leaderboardData.entries.RemoveRange(maxEntries, leaderboardData.entries.Count - maxEntries);
        }

        SaveLeaderboard();
    }

    public List<LeaderboardEntry> GetEntries()
    {
        return new List<LeaderboardEntry>(leaderboardData.entries);
    }

    public void ClearLeaderboard()
    {
        leaderboardData.entries.Clear();
        SaveLeaderboard();
    }

    private void SaveLeaderboard()
    {
        try
        {
            string json = JsonUtility.ToJson(leaderboardData, true);
            File.WriteAllText(SaveFilePath, json);
        }
        catch (Exception e)
        {
            Debug.LogError("Gagal menyimpan leaderboard: " + e.Message);
        }
    }

    private void LoadLeaderboard()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                string json = File.ReadAllText(SaveFilePath);
                LeaderboardData loaded = JsonUtility.FromJson<LeaderboardData>(json);
                leaderboardData = loaded != null && loaded.entries != null
                    ? loaded
                    : new LeaderboardData();
            }
            else
            {
                leaderboardData = new LeaderboardData();
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Gagal memuat leaderboard: " + e.Message);
            leaderboardData = new LeaderboardData();
        }
    }
}