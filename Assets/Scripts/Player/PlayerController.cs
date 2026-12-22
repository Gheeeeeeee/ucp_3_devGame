using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Lane Movement")]
    [SerializeField] private float laneSpacing = 2f;
    [SerializeField] private float laneChangeSpeed = 8f;

    [Header("Forward Movement")]
    [SerializeField] private float forwardSpeed = 3f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Air Slide")]
    [SerializeField] private float airSlideDownSpeed = 20f;

    private float verticalVelocity;

    private CharacterController characterController;
    private Animator animator;

    private int currentLane = 0;
    private float centerX; // Diubah dari centerZ ke centerX

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        centerX = transform.position.x; // Simpan posisi tengah X
    }

    private void Update()
    {
        HandleLaneInput();
        HandleJumpInput();
        HandleSlideInput();
        MoveToLane();
    }

    private void HandleLaneInput()
    {
        if (Keyboard.current == null)
            return;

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
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            characterController.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            animator.SetTrigger("Jump");
        }
    }

    private void HandleSlideInput()
    {
        if (Keyboard.current == null)
            return;

        bool slidePressed =
            Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame;

        if (!slidePressed)
            return;

        animator.SetTrigger("Slide");

        if (!characterController.isGrounded)
        {
            verticalVelocity = -airSlideDownSpeed;
        }
    }

    private void MoveToLane()
    {
        if (characterController.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Jalur kiri (-1), tengah (0), kanan (+1) berada di sumbu X
        float targetX = centerX + (currentLane * laneSpacing);

        float nextX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            laneChangeSpeed * Time.deltaTime
        );

        // X untuk pindah jalur, Y untuk lompat, Z untuk lari maju ke depan
        Vector3 movement = new Vector3(
            nextX - transform.position.x,
            verticalVelocity * Time.deltaTime,
            forwardSpeed * Time.deltaTime
        );

        characterController.Move(movement);
    }
}
