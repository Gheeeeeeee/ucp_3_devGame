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
    private PlayerControls playerControls;

    private float defaultColliderHeight;
    private Vector3 defaultColliderCenter;
    private Coroutine slideCoroutine;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        playerControls = new PlayerControls();

        defaultColliderHeight = characterController.height;
        defaultColliderCenter = characterController.center;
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

        float targetX = centerX + (currentLane * laneSpacing);
        float nextX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            laneChangeSpeed * Time.deltaTime
        );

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

        if (hit.gameObject.CompareTag("Wall"))
        {
            currentLane = Mathf.Clamp(previousLane, -1, 1);
            HandleStumble();
            return;
        }

        if (hit.gameObject.CompareTag("Obstacle"))
        {
            if (hit.normal.y > 0.7f) return;

            bool isFrontHit = hit.normal.z < -0.5f;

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
