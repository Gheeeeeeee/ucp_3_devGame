using UnityEngine;

public class TrackPiece : MonoBehaviour
{
    [Tooltip("Titik ujung depan tempat track berikutnya menempel")]
    public Transform endPoint;

    [Tooltip("Masukkan semua titik Lane (Lane_Left, Lane_Center, Lane_Right) di sini")]
    public Transform[] obstacleSpawnPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
