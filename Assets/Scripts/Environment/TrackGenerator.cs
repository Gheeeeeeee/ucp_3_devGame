using System.Collections.Generic;
using UnityEngine;

public class TrackGenerator : MonoBehaviour
{
    private enum TrackType
    {
        Straight,
        TurnLeft,
        TurnRight
    }

    [Header("Referensi Objek")]
    [SerializeField] private Transform player;
    [SerializeField] private TrackPiece[] straightTrackPrefabs;
    [SerializeField] private TrackPiece[] turnLeftPrefabs;
    [SerializeField] private TrackPiece[] turnRightPrefabs;
    [SerializeField] private ObstaclePooler obstaclePooler;

    [Header("Pengaturan Pool & Lintasan")]
    [SerializeField] private int copiesPerPrefab = 8;        // Jumlah copy pool track lurus
    [SerializeField] private int turnCopiesPerPrefab = 4;    // Jumlah copy pool track belok
    [SerializeField] private int initialTrackCount = 6;      // Jumlah track aktif di depan player
    [SerializeField] private float spawnDistance = 90f;      // Jarak trigger spawn dari ujung track
    [SerializeField] private float despawnDistance = 10f;    // Jarak track didaur ulang di belakang player

    [Header("Pengaturan Belokan")]
    [Range(0f, 1f)]
    [SerializeField] private float turnSpawnChance = 0.25f;  // Peluang muncul belokan
    [SerializeField] private int minStraightBetweenTurns = 2; // Minimal track lurus sebelum belok lagi

    private Vector3 nextSpawnPosition = Vector3.zero;
    private Quaternion nextSpawnRotation = Quaternion.identity;

    // Heading 3 arah anti-tumpuk: 0 = Depan (+Z), -1 = Kiri (-X), 1 = Kanan (+X)
    private int currentHeading = 0;
    private int straightCountSinceTurn = 0;

    private List<TrackPiece> activeTracks = new List<TrackPiece>();
    private List<TrackPiece> straightPool = new List<TrackPiece>();
    private List<TrackPiece> turnLeftPool = new List<TrackPiece>();
    private List<TrackPiece> turnRightPool = new List<TrackPiece>();
    private Dictionary<TrackPiece, TrackType> trackTypeMap = new Dictionary<TrackPiece, TrackType>();

    void Start()
    {
        CreateInitialPool();

        for (int i = 0; i < initialTrackCount; i++)
        {
            // Dua track pertama dibiarkan lurus agar start aman
            if (i < 2)
            {
                SpawnTrack(TrackType.Straight, spawnObstacles: i > 0);
            }
            else
            {
                SpawnNextTrack();
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        // Munculkan track baru saat ujung lintasan berjarak kurang dari spawnDistance dari player
        if (Vector3.Distance(player.position, nextSpawnPosition) < spawnDistance)
        {
            SpawnNextTrack();
        }

        // Kembalikan track paling belakang ke pool jika sudah terlewati sejauh despawnDistance
        if (activeTracks.Count > 0)
        {
            TrackPiece oldestTrack = activeTracks[0];
            float passedDistance = Vector3.Dot(
                player.position - oldestTrack.endPoint.position,
                oldestTrack.endPoint.forward
            );

            if (passedDistance > despawnDistance)
            {
                RecycleOldestTrack(oldestTrack);
            }
        }
    }

    private void CreateInitialPool()
    {
        PopulatePool(straightTrackPrefabs, copiesPerPrefab, straightPool, TrackType.Straight);
        PopulatePool(turnLeftPrefabs, turnCopiesPerPrefab, turnLeftPool, TrackType.TurnLeft);
        PopulatePool(turnRightPrefabs, turnCopiesPerPrefab, turnRightPool, TrackType.TurnRight);
    }

    private void PopulatePool(TrackPiece[] prefabs, int copies, List<TrackPiece> targetPool, TrackType type)
    {
        if (prefabs == null) return;

        foreach (TrackPiece prefab in prefabs)
        {
            if (prefab == null) continue;

            for (int i = 0; i < copies; i++)
            {
                TrackPiece obj = Instantiate(prefab, transform);
                obj.gameObject.SetActive(false);
                targetPool.Add(obj);
                trackTypeMap[obj] = type;
            }
        }
    }

    private void SpawnNextTrack()
    {
        bool canTurn = straightCountSinceTurn >= minStraightBetweenTurns && Random.value < turnSpawnChance;

        if (!canTurn)
        {
            SpawnTrack(TrackType.Straight, spawnObstacles: true);
            return;
        }

        // Aturan 3 arah agar track tidak pernah putar balik dan menabrak dirinya sendiri
        if (currentHeading == 0)
        {
            bool chooseLeft = Random.value < 0.5f;
            if (chooseLeft && turnLeftPool.Count > 0)
            {
                SpawnTrack(TrackType.TurnLeft, spawnObstacles: false);
            }
            else if (turnRightPool.Count > 0)
            {
                SpawnTrack(TrackType.TurnRight, spawnObstacles: false);
            }
            else if (turnLeftPool.Count > 0)
            {
                SpawnTrack(TrackType.TurnLeft, spawnObstacles: false);
            }
            else
            {
                SpawnTrack(TrackType.Straight, spawnObstacles: true);
            }
        }
        else if (currentHeading == -1)
        {
            // Sedang menghadap kiri (-X): hanya boleh belok kanan untuk kembali ke +Z
            if (turnRightPool.Count > 0) SpawnTrack(TrackType.TurnRight, spawnObstacles: false);
            else SpawnTrack(TrackType.Straight, spawnObstacles: true);
        }
        else // currentHeading == 1
        {
            // Sedang menghadap kanan (+X): hanya boleh belok kiri untuk kembali ke +Z
            if (turnLeftPool.Count > 0) SpawnTrack(TrackType.TurnLeft, spawnObstacles: false);
            else SpawnTrack(TrackType.Straight, spawnObstacles: true);
        }
    }

    private void SpawnTrack(TrackType type, bool spawnObstacles)
    {
        List<TrackPiece> pool = GetPool(type);
        if (pool.Count == 0)
        {
            Debug.LogWarning($"Track pool {type} kosong! Tambah nilai copies per prefab.");
            return;
        }

        int randomIndex = Random.Range(0, pool.Count);
        TrackPiece selectedTrack = pool[randomIndex];
        pool.RemoveAt(randomIndex);

        selectedTrack.transform.SetPositionAndRotation(nextSpawnPosition, nextSpawnRotation);
        selectedTrack.gameObject.SetActive(true);
        activeTracks.Add(selectedTrack);

        if (spawnObstacles && obstaclePooler != null)
        {
            obstaclePooler.SpawnObstaclesOnTrack(selectedTrack);
        }

        nextSpawnPosition = selectedTrack.endPoint.position;
        nextSpawnRotation = selectedTrack.endPoint.rotation;

        // Perbarui status heading & penghitung track lurus
        if (type == TrackType.Straight)
        {
            straightCountSinceTurn++;
        }
        else if (type == TrackType.TurnLeft)
        {
            currentHeading--;
            straightCountSinceTurn = 0;
        }
        else if (type == TrackType.TurnRight)
        {
            currentHeading++;
            straightCountSinceTurn = 0;
        }
    }

    private void RecycleOldestTrack(TrackPiece track)
    {
        if (obstaclePooler != null)
        {
            obstaclePooler.ReturnObstaclesFromTrack(track);
        }

        activeTracks.RemoveAt(0);
        track.gameObject.SetActive(false);

        if (trackTypeMap.TryGetValue(track, out TrackType type))
        {
            GetPool(type).Add(track);
        }
    }

    private List<TrackPiece> GetPool(TrackType type)
    {
        switch (type)
        {
            case TrackType.TurnLeft: return turnLeftPool;
            case TrackType.TurnRight: return turnRightPool;
            default: return straightPool;
        }
    }
}