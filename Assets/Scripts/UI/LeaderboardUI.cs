using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LeaderboardUI : MonoBehaviour
{
    [Header("Referensi Prefab LeaderboardPanel")]
    [SerializeField] private Transform entriesContainer;
    [SerializeField] private GameObject rowTemplate;

    private readonly List<GameObject> spawnedRows = new List<GameObject>();

    private void Awake()
    {
        if (rowTemplate != null)
        {
            rowTemplate.SetActive(false);
        }
    }

    private void Start()
    {
        RefreshLeaderboard();
    }

    public void RefreshLeaderboard()
    {
        if (entriesContainer == null || rowTemplate == null)
        {
            Debug.LogWarning("LeaderboardUI: EntriesContainer atau RowTemplate belum diisi di Inspector!");
            return;
        }

        rowTemplate.SetActive(false);

        for (int i = 0; i < spawnedRows.Count; i++)
        {
            if (spawnedRows[i] != null)
            {
                Destroy(spawnedRows[i]);
            }
        }
        spawnedRows.Clear();

        if (LeaderboardManager.Instance == null)
        {
            return;
        }

        List<LeaderboardEntry> entries = LeaderboardManager.Instance.GetEntries();
        for (int i = 0; i < entries.Count; i++)
        {
            GameObject row = Instantiate(rowTemplate, entriesContainer);
            row.name = "LeaderboardRow_" + (i + 1);
            row.SetActive(true);
            spawnedRows.Add(row);

            TMP_Text rankText = FindChildText(row.transform, "Rank");
            TMP_Text nameText = FindChildText(row.transform, "Name");
            TMP_Text scoreText = FindChildText(row.transform, "Score");

            if (rankText != null) rankText.text = (i + 1).ToString();
            if (nameText != null) nameText.text = entries[i].playerName;
            if (scoreText != null) scoreText.text = entries[i].score.ToString();
        }
    }

    private TMP_Text FindChildText(Transform rowTransform, string childName)
    {
        Transform target = rowTransform.Find(childName);
        return target != null ? target.GetComponent<TMP_Text>() : null;
    }
}