using System.Collections.Generic;
using UnityEngine;

public class ObstaclePooler : MonoBehaviour
{
    [Header("Daftar Prefab Obstacle")]
    [SerializeField] private GameObject[] obstaclePrefabs; // Masukkan Obs_Jump, Obs_Slide, Obs_Full_Block
    [SerializeField] private int copiesPerPrefab = 15;     // Diperbesar karena selalu spawn 2 per baris

    [Header("Pengaturan Peluang Baris")]
    [Range(0f, 1f)]
    [SerializeField] private float rowSpawnChance = 1f;    // 1 = selalu muncul di setiap baris

    private List<GameObject> obstaclePool = new List<GameObject>();
    private Dictionary<TrackPiece, List<GameObject>> activeTrackObstacles = new Dictionary<TrackPiece, List<GameObject>>();

    private void Awake()
    {
        CreatePool();
    }

    private void CreatePool()
    {
        foreach (GameObject prefab in obstaclePrefabs)
        {
            for (int i = 0; i < copiesPerPrefab; i++)
            {
                GameObject obj = Instantiate(prefab, transform);
                obj.SetActive(false);
                obstaclePool.Add(obj);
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

            // Pilih 1 jalur acak (0 = Kiri, 1 = Tengah, 2 = Kanan) yang dibiarkan KOSONG
            int emptyLane = Random.Range(0, 3);

            // Dua jalur sisanya PASTI diisi obstacle secara acak
            for (int lane = 0; lane < 3; lane++)
            {
                if (i + lane >= track.obstacleSpawnPoints.Length) break;
                if (lane == emptyLane) continue; // Lewati 1 jalur kosong

                Transform spawnPoint = track.obstacleSpawnPoints[i + lane];
                GameObject obs = GetFromPool();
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
            obstaclePool.Add(obs);
        }

        activeTrackObstacles.Remove(track);
    }

    private GameObject GetFromPool()
    {
        if (obstaclePool.Count == 0)
        {
            Debug.LogWarning("Obstacle pool habis! Naikkan nilai Copies Per Prefab.");
            return null;
        }

        int randomIndex = Random.Range(0, obstaclePool.Count);
        GameObject obj = obstaclePool[randomIndex];
        obstaclePool.RemoveAt(randomIndex);
        return obj;
    }
}
