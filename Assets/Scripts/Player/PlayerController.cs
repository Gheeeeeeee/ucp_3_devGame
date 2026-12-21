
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
    private float centerZ;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        centerZ = transform.position.z;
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

    // Mainkan animasi Slide
    animator.SetTrigger("Slide");

    // Jika masih di udara, dorong karakter ke bawah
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

        float targetZ = centerZ - (currentLane * laneSpacing);

        float nextZ = Mathf.MoveTowards(
            transform.position.z,
            targetZ,
            laneChangeSpeed * Time.deltaTime
        );

        Vector3 movement = new Vector3(
            forwardSpeed * Time.deltaTime,
            verticalVelocity * Time.deltaTime,
            nextZ - transform.position.z
        );

        characterController.Move(movement);
    }
}
