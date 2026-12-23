using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Lane Movement")]
    [SerializeField] private float laneSpacing = 2f;
    [SerializeField] private float laneChangeSpeed = 15f;
    [SerializeField] private float centerX = 0f;

    [Header("Forward Movement")]
    [SerializeField] private float forwardSpeed = 10f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.8f;
    [SerializeField] private float gravity = -30f;

    [Header("Slide")]
    [SerializeField] private float slideDuration = 0.8f;
    [SerializeField] private float slideColliderHeight = 0.8f;
    [SerializeField] private float airSlideDownSpeed = 25f;

    [Header("Mechanics")]
    [SerializeField] private ChaserController chaserController;
    [SerializeField] private float stumbleCooldown = 0.5f;

    private float verticalVelocity;
    private int currentLane = 0;
    private int previousLane = 0;
    private float lastStumbleTime = -10f;

    private CharacterController characterController;
    private Animator animator;

    // Menyimpan ukuran asli collider sebelum slide
    private float defaultColliderHeight;
    private Vector3 defaultColliderCenter;
    private Coroutine slideCoroutine;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        defaultColliderHeight = characterController.height;
        defaultColliderCenter = characterController.center;
    }

    private void Update()
    {
        // Hentikan kontrol jika permainan sudah Game Over
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        HandleLaneInput();
        HandleJumpInput();
        HandleSlideInput();
        MovePlayer();
    }

    private void HandleLaneInput()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame ||
            Keyboard.current.aKey.wasPressedThisFrame)
        {
            // Izinkan geser sampai -2 agar bisa menyenggol pagar kiri (Wall)
            if (currentLane > -2)
            {
                previousLane = currentLane;
                currentLane--;
            }
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame ||
                 Keyboard.current.dKey.wasPressedThisFrame)
        {
            // Izinkan geser sampai +2 agar bisa menyenggol pagar kanan (Wall)
            if (currentLane < 2)
            {
                previousLane = currentLane;
                currentLane++;
            }
        }
    }

    private void HandleJumpInput()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            characterController.isGrounded)
        {
            // Batalkan mode slide jika pemain langsung melompat saat sedang slide
            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                ResetCollider();
            }

            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null) animator.SetTrigger("Jump");
        }
    }

    private void HandleSlideInput()
    {
        if (Keyboard.current == null) return;

        bool slidePressed =
            Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame;

        if (!slidePressed) return;

        if (animator != null) animator.SetTrigger("Slide");

        // Jika masih di udara, langsung banting karakter ke bawah
        if (!characterController.isGrounded)
        {
            verticalVelocity = -airSlideDownSpeed;
        }

        // Kecilkan hitbox CharacterController sementara waktu
        if (slideCoroutine != null) StopCoroutine(slideCoroutine);
        slideCoroutine = StartCoroutine(SlideRoutine());
    }

    private IEnumerator SlideRoutine()
    {
        characterController.height = slideColliderHeight;
        characterController.center = new Vector3(
            defaultColliderCenter.x,
            slideColliderHeight * 0.5f,
            defaultColliderCenter.z
        );

        yield return new WaitForSeconds(slideDuration);

        ResetCollider();
        slideCoroutine = null;
    }

    private void ResetCollider()
    {
        characterController.height = defaultColliderHeight;
        characterController.center = defaultColliderCenter;
    }

    private void MovePlayer()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Target posisi X sesuai jalur (-4, -2, 0, +2, atau +4)
        float targetX = centerX + (currentLane * laneSpacing);
        float nextX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            laneChangeSpeed * Time.deltaTime
        );

        // Gabungkan gerakan sumbu X (pindah jalur), Y (lompat/gravitasi), dan Z (lari maju)
        Vector3 movement = new Vector3(
            nextX - transform.position.x,
            verticalVelocity * Time.deltaTime,
            forwardSpeed * Time.deltaTime
        );

        characterController.Move(movement);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        // 1. Jika menyenggol pagar pembatas kiri/kanan (Tag: "Wall")
        if (hit.gameObject.CompareTag("Wall"))
        {
            // Pantulkan kembali ke jalur terluar yang aman (-1 atau +1)
            currentLane = Mathf.Clamp(previousLane, -1, 1);
            HandleStumble();
            return;
        }

        // 2. Jika menabrak rintangan (Tag: "Obstacle")
        if (hit.gameObject.CompareTag("Obstacle"))
        {
            // Abaikan jika mendarat tepat di atas permukaan atas obstacle
            if (hit.normal.y > 0.7f) return;

            // Cek apakah tabrakan langsung dari depan (normal.z mengarah ke -Z)
            bool isFrontHit = hit.normal.z < -0.5f;

            if (isFrontHit)
            {
                TriggerLose();
            }
            else
            {
                // Senggolan samping saat pindah jalur -> pantulkan balik ke jalur asal
                currentLane = Mathf.Clamp(previousLane, -1, 1);
                HandleStumble();
            }
        }
    }

    private void HandleStumble()
    {
        // Cooldown singkat agar tidak terdeteksi 2 kali dalam sekali senggol
        if (Time.time - lastStumbleTime < stumbleCooldown) return;
        lastStumbleTime = Time.time;

        if (animator != null) animator.SetTrigger("Stumble");

        if (chaserController != null)
        {
            if (chaserController.IsChasing)
            {
                // Menyenggol lagi saat sedang dalam periode dikejar -> Game Over
                TriggerLose();
            }
            else
            {
                // Senggolan pertama -> Pengejar muncul di frame kamera
                chaserController.TriggerChase();
            }
        }
    }

    private void TriggerLose()
    {
        if (animator != null) animator.SetTrigger("Hit");
        if (chaserController != null) chaserController.CatchPlayer();
        if (GameManager.Instance != null) GameManager.Instance.TriggerGameOver();
    }
}
