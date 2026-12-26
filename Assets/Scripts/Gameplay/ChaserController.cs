using System.Collections;
using UnityEngine;

public class ChaserController : MonoBehaviour
{
    [Header("Referensi & Posisi Z Lokal")]
    [SerializeField] private Transform chaserTransform; // Masukkan GuardRoot
    [SerializeField] private float hiddenZ = -5f;       // Di belakang kamera (luar layar)
    [SerializeField] private float chaseZ = -1f;        // Jarak berhenti mengejar di layar
    [SerializeField] private float catchZ = 0f;         // Jarak menyergap saat Game Over

    [Header("Kecepatan & Durasi")]
    [SerializeField] private float enterSpeed = 7f;     // Kecepatan maju masuk kamera
    [SerializeField] private float exitSpeed = 4.5f;    // Kecepatan melambat keluar kamera
    [SerializeField] private float chaseDuration = 3f;  // Lama guard bertahan di layar

    public bool IsChasing { get; private set; }
    private Coroutine activeRoutine;
    private Animator chaserAnimator;

    private void Start()
    {
        if (chaserTransform == null) return;

        chaserAnimator = chaserTransform.GetComponentInChildren<Animator>(true);
        SetZ(hiddenZ);
        chaserTransform.gameObject.SetActive(false);
    }

    public void TriggerChase()
    {
        if (chaserTransform == null) return;

        IsChasing = true;

        // Jika masih nonaktif, pastikan posisi awal di luar kamera sebelum SetActive(true)
        if (!chaserTransform.gameObject.activeSelf)
        {
            SetZ(hiddenZ);
            chaserTransform.gameObject.SetActive(true);
        }

        if (chaserAnimator != null) chaserAnimator.speed = 1f;

        RestartRoutine(ChaseFlowRoutine());
    }

    public void CatchPlayer()
    {
        if (chaserTransform == null) return;

        IsChasing = false;

        if (!chaserTransform.gameObject.activeSelf)
        {
            SetZ(hiddenZ);
            chaserTransform.gameObject.SetActive(true);
        }

        if (chaserAnimator != null) chaserAnimator.speed = 1f;

        RestartRoutine(CatchFlowRoutine());
    }

    private IEnumerator ChaseFlowRoutine()
    {
        // 1. Masuk perlahan dari luar frame kamera ke jarak kejar
        yield return MoveToZ(chaseZ, enterSpeed);

        // 2. Bertahan di jarak tersebut selama durasi pengejaran
        yield return new WaitForSeconds(chaseDuration);

        // 3. Status kejar selesai, guard melambat & mundur keluar kamera
        IsChasing = false;
        yield return MoveToZ(hiddenZ, exitSpeed);

        // 4. Nonaktifkan objek setelah berada di luar frame kamera
        chaserTransform.gameObject.SetActive(false);
        activeRoutine = null;
    }

    private IEnumerator CatchFlowRoutine()
    {
        // 1. Tunggu sampai guard selesai berlari ke koordinat player (catchZ)
        yield return MoveToZ(catchZ, enterSpeed * 1.5f);

        // 2. Setelah sampai, hentikan animasi lari guard
        if (chaserAnimator != null)
        {
            chaserAnimator.speed = 0f;
        }

        activeRoutine = null;
    }

    private IEnumerator MoveToZ(float targetZ, float speed)
    {
        while (!Mathf.Approximately(chaserTransform.localPosition.z, targetZ))
        {
            float nextZ = Mathf.MoveTowards(chaserTransform.localPosition.z, targetZ, speed * Time.deltaTime);
            SetZ(nextZ);
            yield return null;
        }
    }

    private void RestartRoutine(IEnumerator routine)
    {
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(routine);
    }

    private void SetZ(float z)
    {
        Vector3 pos = chaserTransform.localPosition;
        pos.z = z;
        chaserTransform.localPosition = pos;
    }
}