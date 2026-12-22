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

    private float verticalVelocity;
    private int currentLane = 0;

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
            currentLane = Mathf.Max(currentLane - 1, -1);
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame ||
                 Keyboard.current.dKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Min(currentLane + 1, 1);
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

        // Target posisi X sesuai jalur (-2, 0, atau +2)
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
}
