using UnityEngine;
using System.Collections.Generic;

public class TrackGenerator : MonoBehaviour
{
    [Header("Referensi Objek")]
    [SerializeField] private Transform player;
    [SerializeField] private TrackPiece[] straightTrackPrefabs; // Masukkan track1 - Track4

    [Header("Pengaturan Lintasan")]
    [SerializeField] private int initialTrackCount = 6;     // Jumlah track aktif di depan player
    [SerializeField] private float spawnDistance = 60f;      // Jarak trigger munculnya track baru
    [SerializeField] private float despawnDistance = 30f;    // Jarak track disembunyikan di belakang player

    private Vector3 nextSpawnPosition = Vector3.zero;
    private Quaternion nextSpawnRotation = Quaternion.identity;

    private List<TrackPiece> activeTracks = new List<TrackPiece>();
    private List<TrackPiece> trackPool = new List<TrackPiece>();

    void Start()
    {
        // 1. Buat kolam (Object Pool) dari 4 variasi track lurus
        CreateInitialPool();

        // 2. Munculkan beberapa track pertama sebagai jalan awal
        for (int i = 0; i < initialTrackCount; i++)
        {
            SpawnStraightTrack();
        }
    }

    void Update()
    {
        if (player == null) return;

        // Munculkan track baru jika player mendekati ujung lintasan
        if (Vector3.Distance(player.position, nextSpawnPosition) < spawnDistance)
        {
            SpawnStraightTrack();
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
        // Siapkan masing-masing 2 salinan dari tiap prefab ke dalam pool
        foreach (TrackPiece prefab in straightTrackPrefabs)
        {
            for (int i = 0; i < 2; i++)
            {
                TrackPiece obj = Instantiate(prefab, transform);
                obj.gameObject.SetActive(false);
                trackPool.Add(obj);
            }
        }
    }

    private void SpawnStraightTrack()
    {
        if (trackPool.Count == 0) return;

        // Ambil salah satu track secara acak dari pool yang sedang tidak aktif
        int randomIndex = Random.Range(0, trackPool.Count);
        TrackPiece selectedTrack = trackPool[randomIndex];
        trackPool.RemoveAt(randomIndex);

        // Posisikan tepat di ujung track sebelumnya
        selectedTrack.transform.SetPositionAndRotation(nextSpawnPosition, nextSpawnRotation);
        selectedTrack.gameObject.SetActive(true);
        activeTracks.Add(selectedTrack);

        // Perbarui posisi & rotasi untuk track berikutnya
        nextSpawnPosition = selectedTrack.endPoint.position;
        nextSpawnRotation = selectedTrack.endPoint.rotation;
    }

    private void RecycleOldestTrack(TrackPiece track)
    {
        activeTracks.RemoveAt(0);
        track.gameObject.SetActive(false);
        trackPool.Add(track);
    }
}
