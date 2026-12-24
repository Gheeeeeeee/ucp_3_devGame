using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ObstaclePooler : MonoBehaviour
{
    [Header("Daftar Prefab Obstacle")]
    [SerializeField] private GameObject[] obstaclePrefabs; // Masukkan Obs_Jump, Obs_Slide, Obs_Full_Block
    [SerializeField] private int copiesPerPrefab = 20;     // Dinaikkan karena sekarang selalu spawn 3 per baris
    [SerializeField] private string fullBlockKeyword = "Full_Block"; // Kata kunci nama prefab full block

    [Header("Pengaturan Peluang Baris")]
    [Range(0f, 1f)]
    [SerializeField] private float rowSpawnChance = 1f;    // 1 = selalu muncul di setiap baris

    private List<GameObject> fullBlockPool = new List<GameObject>();
    private List<GameObject> passablePool = new List<GameObject>();
    private Dictionary<GameObject, bool> isFullBlockMap = new Dictionary<GameObject, bool>();
    private Dictionary<TrackPiece, List<GameObject>> activeTrackObstacles = new Dictionary<TrackPiece, List<GameObject>>();

    private void Awake()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        foreach (GameObject prefab in obstaclePrefabs)
        {
            if (prefab == null) continue;

            bool isFullBlock = prefab.name.IndexOf(fullBlockKeyword, StringComparison.OrdinalIgnoreCase) >= 0;

            for (int i = 0; i < copiesPerPrefab; i++)
            {
                GameObject obj = Instantiate(prefab, transform);
                obj.SetActive(false);

                isFullBlockMap[obj] = isFullBlock;
                if (isFullBlock) fullBlockPool.Add(obj);
                else passablePool.Add(obj);
            }
        }
    }

    public void SpawnObstaclesOnTrack(TrackPiece track)
    {
        if (track.obstacleSpawnPoints == null || track.obstacleSpawnPoints.Length == 0)
            return;

        List<GameObject> spawnedList = new List<GameObject>();

        // Proses per 3 titik (1 baris = Lane_Left, Lane_Center, Lane_Right)
        for (int i = 0; i < track.obstacleSpawnPoints.Length; i += 3)
        {
            if (Random.value > rowSpawnChance) continue;

            int laneCount = Mathf.Min(3, track.obstacleSpawnPoints.Length - i);

            // Pilih 1 lane acak yang PASTI mendapat obstacle non-Full_Block (Jump / Slide)
            // agar ketiga lane terisi tetapi pemain tetap selalu punya jalan lewat
            int guaranteedPassableLane = Random.Range(0, laneCount);

            for (int lane = 0; lane < laneCount; lane++)
            {
                Transform spawnPoint = track.obstacleSpawnPoints[i + lane];
                GameObject obs = (lane == guaranteedPassableLane)
                    ? GetPassableFromPool()
                    : GetAnyFromPool();

                if (obs != null)
                {
                    obs.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
                    obs.SetActive(true);
                    spawnedList.Add(obs);
                }
            }
        }

        activeTrackObstacles[track] = spawnedList;
    }

    public void ReturnObstaclesFromTrack(TrackPiece track)
    {
        if (!activeTrackObstacles.ContainsKey(track)) return;

        foreach (GameObject obs in activeTrackObstacles[track])
        {
            obs.SetActive(false);

            if (isFullBlockMap.TryGetValue(obs, out bool isFullBlock) && isFullBlock)
                fullBlockPool.Add(obs);
            else
                passablePool.Add(obs);
        }

        activeTrackObstacles.Remove(track);
    }

    private GameObject GetPassableFromPool()
    {
        if (passablePool.Count == 0)
        {
            Debug.LogWarning("Passable obstacle pool habis! Naikkan nilai Copies Per Prefab.");
            return null;
        }

        int randomIndex = Random.Range(0, passablePool.Count);
        GameObject obj = passablePool[randomIndex];
        passablePool.RemoveAt(randomIndex);
        return obj;
    }

    private GameObject GetAnyFromPool()
    {
        int totalCount = fullBlockPool.Count + passablePool.Count;
        if (totalCount == 0)
        {
            Debug.LogWarning("Obstacle pool habis! Naikkan nilai Copies Per Prefab.");
            return null;
        }

        int randomIndex = Random.Range(0, totalCount);
        if (randomIndex < fullBlockPool.Count)
        {
            GameObject obj = fullBlockPool[randomIndex];
            fullBlockPool.RemoveAt(randomIndex);
            return obj;
        }
        else
        {
            int passableIndex = randomIndex - fullBlockPool.Count;
            GameObject obj = passablePool[passableIndex];
            passablePool.RemoveAt(passableIndex);
            return obj;
        }
    }
}