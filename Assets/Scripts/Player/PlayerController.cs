using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerCombat))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;
    public float acceleration = 10f;
    public float deceleration = 15f;
    public float airControlMultiplier = 0.5f;

    [Header("Sprint Settings")]
    public float sprintMultiplier = 1.5f;

    [Header("Look Settings")]
    public Camera playerCamera;
    public float mouseSensitivity = 1f;
    public float controllerSensitivity = 100f;
    public float verticalClampMin = -85f;
    public float verticalClampMax = 85f;

    [Header("Camera Bob Settings")]
    public float bobAmount = 0.05f;
    public float bobSpeed = 10f;

    [Header("FOV Settings")]
    public float normalFOV = 60f;
    public float sprintFOV = 75f;
    public float fovSmoothSpeed = 8f;

    [Header("Jump/Land Bob Settings")]
    public float jumpBobAmount = 0.05f;
    public float jumpBobSpeed = 5f;

    private CharacterController controller;
    private PlayerControls controls;
    private PlayerCombat combat;
    private Animator anim;

    // Inputs
    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool jumpPressed;
    private bool sprintPressed;

    // Movement
    private Vector3 velocity;
    private Vector3 currentVelocity;
    private bool isGrounded;
    private bool isSprinting;

    // Look
    private float xRotation = 0f;

    // Camera bob
    private Vector3 initialCameraPos;
    private float bobTimer = 0f;

    // Jump coyote
    public float coyoteTime = 0.1f;
    private float coyoteTimer;

    // Jump/Land bob
    private float jumpLandOffset = 0f;
    private bool wasGroundedLastFrame = true;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controls = new PlayerControls();
        combat = GetComponent<PlayerCombat>();
        anim = GetComponentInChildren<Animator>();
        initialCameraPos = playerCamera.transform.localPosition;
    }

    private void OnEnable()
    {
        controls.Enable();
        var onFoot = controls.OnFoot;

        // Movement input
        onFoot.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        onFoot.Movement.canceled += ctx => moveInput = Vector2.zero;

        // Look input
        onFoot.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        onFoot.Look.canceled += ctx => lookInput = Vector2.zero;

        // Jump input
        if (onFoot.Jump != null)
            onFoot.Jump.performed += ctx => jumpPressed = true;

        // Sprint input
        if (onFoot.Sprint != null)
        {
            onFoot.Sprint.performed += ctx => sprintPressed = true;
            onFoot.Sprint.canceled += ctx => sprintPressed = false;
        }

        // Attack input → now uses Swing
        if (onFoot.Attack != null)
            onFoot.Attack.performed += ctx => combat.Swing();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Update()
    {
        HandleMovement();
        HandleLook();
        HandleCameraBob();
        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        bool isWalking = moveInput.magnitude > 0.1f && !isSprinting;

        anim.SetBool("IsWalking", isWalking);
        anim.SetBool("IsRunning", isSprinting);
        anim.SetBool("IsGrounded", isGrounded);
    }

    #region Movement

    private void HandleMovement()
    {
        // Ground check
        isGrounded = controller.isGrounded;

        // Detect jump/landing for bob
        bool justLanded = !wasGroundedLastFrame && isGrounded;
        bool justJumped = wasGroundedLastFrame && !isGrounded;

        if (justJumped)
            jumpLandOffset = -jumpBobAmount;
        if (justLanded)
            jumpLandOffset = jumpBobAmount;

        wasGroundedLastFrame = isGrounded;

        // Ground handling
        if (isGrounded)
        {
            velocity.y = -2f;
            coyoteTimer = coyoteTime;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
            coyoteTimer -= Time.deltaTime;
        }

        // Jump
        if (jumpPressed && coyoteTimer > 0f)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpPressed = false;
            coyoteTimer = 0f;
        }

        // Flatten axes
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // Sprint only on ground and moving
        isSprinting = sprintPressed && moveInput.magnitude > 0.1f && isGrounded;

        // Target movement
        Vector3 targetMove = right * moveInput.x + forward * moveInput.y;
        if (targetMove.magnitude > 1f) targetMove.Normalize();

        // Apply sprint multiplier
        float currentSpeed = moveSpeed * (isSprinting ? sprintMultiplier : 1f);
        targetMove *= currentSpeed;

        // Smooth movement
        float smooth = targetMove.magnitude > 0.01f ? acceleration : deceleration;
        float controlMultiplier = isGrounded ? 1f : airControlMultiplier;
        currentVelocity = Vector3.MoveTowards(currentVelocity, targetMove, smooth * Time.deltaTime * controlMultiplier);

        // Apply movement
        controller.Move(currentVelocity * Time.deltaTime);
        controller.Move(Vector3.up * velocity.y * Time.deltaTime);
    }

    #endregion

    #region Look

    private void HandleLook()
    {
        float deltaX;
        float deltaY;

        if (Gamepad.current != null)
        {
            deltaX = lookInput.x * controllerSensitivity * Time.deltaTime;
            deltaY = lookInput.y * controllerSensitivity * Time.deltaTime;
        }
        else
        {
            deltaX = lookInput.x * mouseSensitivity;
            deltaY = lookInput.y * mouseSensitivity;
        }

        xRotation -= deltaY;
        xRotation = Mathf.Clamp(xRotation, verticalClampMin, verticalClampMax);
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * deltaX);

        float targetFOV = isSprinting ? sprintFOV : normalFOV;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * fovSmoothSpeed);
    }

    #endregion

    #region Camera Bob

    private void HandleCameraBob()
    {
        Vector3 targetPos = initialCameraPos;

        if (moveInput.magnitude > 0.1f && isGrounded)
        {
            bobTimer += Time.deltaTime * bobSpeed;
            float yOffset = Mathf.Sin(bobTimer) * bobAmount;
            targetPos += new Vector3(0, yOffset, 0);
        }
        else
        {
            bobTimer = 0f;
        }

        jumpLandOffset = Mathf.Lerp(jumpLandOffset, 0f, Time.deltaTime * jumpBobSpeed);
        targetPos += new Vector3(0, jumpLandOffset, 0);

        playerCamera.transform.localPosition = targetPos;
    }

    #endregion
}