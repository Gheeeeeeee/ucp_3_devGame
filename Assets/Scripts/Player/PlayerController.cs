using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Lane Movement")]
    [SerializeField] private float laneSpacing = 2f;
    [SerializeField] private float laneChangeSpeed = 15f;

    [Header("Forward Movement")]
    [SerializeField] private float forwardSpeed = 10f;

    [Header("Turn Settings")]
    [SerializeField] private float turnSpeed = 720f; // Kecepatan putar (derajat/detik)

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
    private PlayerControls playerControls;

    private float defaultColliderHeight;
    private Vector3 defaultColliderCenter;
    private Coroutine slideCoroutine;

    // Variabel untuk mekanik belok 90 derajat
    private Vector3 laneAnchor;
    private TurnZone activeTurnZone;
    private bool isTurning;
    private Quaternion targetRotation;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        playerControls = new PlayerControls();

        defaultColliderHeight = characterController.height;
        defaultColliderCenter = characterController.center;

        laneAnchor = transform.position;
        targetRotation = transform.rotation;
    }

    private void OnEnable()
    {
        playerControls.Player.Enable();
        playerControls.Player.MoveLane.performed += OnMoveLanePerformed;
        playerControls.Player.Jump.performed += OnJumpPerformed;
        playerControls.Player.Slide.performed += OnSlidePerformed;
    }

    private void OnDisable()
    {
        playerControls.Player.MoveLane.performed -= OnMoveLanePerformed;
        playerControls.Player.Jump.performed -= OnJumpPerformed;
        playerControls.Player.Slide.performed -= OnSlidePerformed;
        playerControls.Player.Disable();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        MovePlayer();
    }

    // Callback saat tombol A / Left Arrow (-1) atau D / Right Arrow (+1) ditekan
    private void OnMoveLanePerformed(InputAction.CallbackContext context)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        float direction = context.ReadValue<float>();

        // Opsi A (Kontekstual): jika di dalam TurnZone yang belum dipakai, cek input belok
        if (!isTurning && activeTurnZone != null && !activeTurnZone.HasBeenUsed)
        {
            bool wantLeft = direction < 0f && activeTurnZone.turnDirection == TurnDirection.Left;
            bool wantRight = direction > 0f && activeTurnZone.turnDirection == TurnDirection.Right;

            if (wantLeft || wantRight)
            {
                StartTurn(activeTurnZone);
                return;
            }
        }

        // Di luar TurnZone (atau arah berlawanan), lakukan pindah lane biasa (Skenario B: -2 s/d 2)
        if (isTurning) return;

        if (direction < 0f && currentLane > -2)
        {
            previousLane = currentLane;
            currentLane--;
        }
        else if (direction > 0f && currentLane < 2)
        {
            previousLane = currentLane;
            currentLane++;
        }
    }

    private void StartTurn(TurnZone zone)
    {
        zone.MarkAsUsed();
        laneAnchor = zone.GetAnchorPosition();

        float angle = (float)zone.turnDirection;
        float snappedY = Mathf.Round((transform.eulerAngles.y + angle) / 90f) * 90f;
        targetRotation = Quaternion.Euler(0f, snappedY, 0f);

        currentLane = 0;
        previousLane = 0;
        activeTurnZone = null;

        StartCoroutine(TurnRoutine(targetRotation));
    }

    private IEnumerator TurnRoutine(Quaternion endRotation)
    {
        isTurning = true;

        while (Quaternion.Angle(transform.rotation, endRotation) > 0.5f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                endRotation,
                turnSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.rotation = endRotation;
        isTurning = false;
    }

    // Callback saat tombol W atau Up Arrow ditekan
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        if (characterController.isGrounded)
        {
            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                slideCoroutine = null;
                ResetCollider();
            }

            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
            {
                animator.ResetTrigger("Slide");
                animator.SetTrigger("Jump");
            }
        }
    }

    // Callback saat tombol S atau Down Arrow ditekan
    private void OnSlidePerformed(InputAction.CallbackContext context)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        // Abaikan input jika karakter sedang dalam proses slide (mencegah trigger menumpuk)
        if (slideCoroutine != null)
            return;

        if (animator != null)
        {
            animator.ResetTrigger("Jump");
            animator.SetTrigger("Slide");
        }

        if (!characterController.isGrounded)
        {
            verticalVelocity = -airSlideDownSpeed;
        }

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

        if (animator != null)
        {
            animator.ResetTrigger("Slide");
        }
    }

    private void MovePlayer()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Gunakan arah target saat sedang berbelok agar langsung mengarah ke tengah jalur baru
        Vector3 moveForward = isTurning ? (targetRotation * Vector3.forward) : transform.forward;
        Vector3 moveRight = isTurning ? (targetRotation * Vector3.right) : transform.right;

        float currentLateral = Vector3.Dot(transform.position - laneAnchor, moveRight);
        float targetLateral = currentLane * laneSpacing;
        float nextLateral = Mathf.MoveTowards(
            currentLateral,
            targetLateral,
            laneChangeSpeed * Time.deltaTime
        );

        Vector3 movement =
            (moveForward * forwardSpeed * Time.deltaTime) +
            (moveRight * (nextLateral - currentLateral)) +
            (Vector3.up * verticalVelocity * Time.deltaTime);

        characterController.Move(movement);
    }

    private void OnTriggerEnter(Collider other)
    {
        TurnZone zone = other.GetComponent<TurnZone>();
        if (zone != null && !zone.HasBeenUsed)
        {
            activeTurnZone = zone;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        TurnZone zone = other.GetComponent<TurnZone>();
        if (zone != null && activeTurnZone == zone)
        {
            activeTurnZone = null;
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        bool isFrontHit = Vector3.Dot(hit.normal, transform.forward) < -0.5f;

        if (hit.gameObject.CompareTag("Wall"))
        {
            if (isTurning) return;

            if (isFrontHit)
            {
                // Menabrak tembok depan di ujung belokan (lupa belok) -> langsung Game Over
                TriggerLose();
            }
            else
            {
                // Menabrak dinding samping (Skenario B) -> pantul & picu Guard Pursuit
                currentLane = Mathf.Clamp(previousLane, -1, 1);
                HandleStumble();
            }
            return;
        }

        if (hit.gameObject.CompareTag("Obstacle"))
        {
            if (hit.normal.y > 0.7f) return;

            if (isFrontHit)
            {
                TriggerLose();
            }
            else
            {
                currentLane = Mathf.Clamp(previousLane, -1, 1);
                HandleStumble();
            }
        }
    }

    private void HandleStumble()
    {
        if (Time.time - lastStumbleTime < stumbleCooldown) return;
        lastStumbleTime = Time.time;

        if (animator != null) animator.SetTrigger("Stumble");

        if (chaserController != null)
        {
            if (chaserController.IsChasing)
            {
                TriggerLose();
            }
            else
            {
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