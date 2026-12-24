using UnityEngine;

public enum TurnDirection
{
    Left = -90,
    Right = 90
}

public class TurnZone : MonoBehaviour
{
    [Header("Pengaturan Belokan")]
    [Tooltip("Pilih Left (-90 derajat) atau Right (+90 derajat)")]
    public TurnDirection turnDirection = TurnDirection.Right;

    [Tooltip("Titik tengah awal jalur keluar setelah belok. Jika kosong, otomatis memakai posisi TurnZone ini.")]
    public Transform exitLaneAnchor;

    // Penanda agar 1 belokan hanya bisa dipakai 1 kali per lewat
    public bool HasBeenUsed { get; private set; }

    private void OnEnable()
    {
        // Penting untuk Object Pooling: reset otomatis saat track diaktifkan ulang
        HasBeenUsed = false;
    }

    public void MarkAsUsed()
    {
        HasBeenUsed = true;
    }

    public Vector3 GetAnchorPosition()
    {
        return exitLaneAnchor != null ? exitLaneAnchor.position : transform.position;
    }
}