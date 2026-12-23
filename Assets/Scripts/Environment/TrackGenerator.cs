using UnityEngine;
using System.Collections.Generic;

public class TrackGenerator : MonoBehaviour
{
    [Header("Referensi Objek")]
    [SerializeField] private Transform player;
    [SerializeField] private TrackPiece[] straightTrackPrefabs;
    [SerializeField] private ObstaclePooler obstaclePooler;

    [Header("Pengaturan Pool & Lintasan")]
    [SerializeField] private int copiesPerPrefab = 8;        // Minimal 8 jika baru tes 1 prefab
    [SerializeField] private int initialTrackCount = 6;      // Jumlah track aktif di depan player
    [SerializeField] private float spawnDistance = 90f;      // Jarak trigger spawn (3x panjang track 30)
    [SerializeField] private float despawnDistance = 5f;    // Jarak track didaur ulang di belakang player

    private Vector3 nextSpawnPosition = Vector3.zero;
    private Quaternion nextSpawnRotation = Quaternion.identity;

    private List<TrackPiece> activeTracks = new List<TrackPiece>();
    private List<TrackPiece> trackPool = new List<TrackPiece>();

    void Start()
    {
        CreateInitialPool();

        for (int i = 0; i < initialTrackCount; i++)
        {
            // Track pertama (i == 0) dibiarkan kosong agar player aman saat start
            SpawnStraightTrack(spawnObstacles: i > 0);
        }
    }

    void Update()
    {
        if (player == null) return;

        // Munculkan track baru saat ujung lintasan berjarak kurang dari spawnDistance di depan player
        if (nextSpawnPosition.z - player.position.z < spawnDistance)
        {
            SpawnStraightTrack(spawnObstacles: true);
        }

        // Kembalikan track paling belakang ke pool jika sudah jauh terlewati
        if (activeTracks.Count > 0)
        {
            TrackPiece oldestTrack = activeTracks[0];
            if (player.position.z - oldestTrack.endPoint.position.z > despawnDistance)
            {
                RecycleOldestTrack(oldestTrack);
            }
        }
    }

    private void CreateInitialPool()
    {
        foreach (TrackPiece prefab in straightTrackPrefabs)
        {
            for (int i = 0; i < copiesPerPrefab; i++)
            {
                TrackPiece obj = Instantiate(prefab, transform);
                obj.gameObject.SetActive(false);
                trackPool.Add(obj);
            }
        }
    }

    private void SpawnStraightTrack(bool spawnObstacles = true)
    {
        if (trackPool.Count == 0)
        {
            Debug.LogWarning("Track pool kosong! Tambah nilai Copies Per Prefab.");
            return;
        }

        int randomIndex = Random.Range(0, trackPool.Count);
        TrackPiece selectedTrack = trackPool[randomIndex];
        trackPool.RemoveAt(randomIndex);

        selectedTrack.transform.SetPositionAndRotation(nextSpawnPosition, nextSpawnRotation);
        selectedTrack.gameObject.SetActive(true);
        activeTracks.Add(selectedTrack);

        // Munculkan obstacle di titik spawn track ini
        if (spawnObstacles && obstaclePooler != null)
        {
            obstaclePooler.SpawnObstaclesOnTrack(selectedTrack);
        }

        nextSpawnPosition = selectedTrack.endPoint.position;
        nextSpawnRotation = selectedTrack.endPoint.rotation;
    }

    private void RecycleOldestTrack(TrackPiece track)
    {
        // Kembalikan semua obstacle yang menempel di track ini ke pool sebelum track dimatikan
        if (obstaclePooler != null)
        {
            obstaclePooler.ReturnObstaclesFromTrack(track);
        }

        activeTracks.RemoveAt(0);
        track.gameObject.SetActive(false);
        trackPool.Add(track);
    }
}
