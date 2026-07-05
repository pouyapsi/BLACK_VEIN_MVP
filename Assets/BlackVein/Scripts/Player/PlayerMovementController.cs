using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 6.2f;
    public float crouchSpeed = 2.2f;
    public float rotationSpeed = 12f;
    public float gravity = -20f;

    [Header("Dodge Settings")]
    public float dodgeSpeed = 12f;
    public float dodgeDuration = 0.35f;
    public float dodgeCooldown = 0.6f;

    [Header("Crouch Settings")]
    public float standingHeight = 2f;
    public float crouchingHeight = 1.5f;
    public float crouchTransitionSpeed = 10f;

    private CharacterController characterController;
    private Vector3 verticalVelocity;

    private bool isCrouching;
    private bool isDodging;

    private float dodgeTimer;
    private float dodgeCooldownTimer;

    private Vector3 dodgeDirection;
    private Vector3 lastMoveDirection = Vector3.forward;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        standingHeight = characterController.height;
    }

    private void Update()
    {
        UpdateCooldowns();
        UpdateCrouchInput();
        UpdateGravity();

        Vector2 moveInput = ReadMoveInput();
        Vector3 moveDirection = GetCameraRelativeDirection(moveInput);

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = moveDirection;
        }

        if (ReadDodgePressed() && CanDodge())
        {
            StartDodge(moveDirection);
        }

        if (isDodging)
        {
            HandleDodge();
            UpdateCrouchHeight();
            return;
        }

        HandleNormalMovement(moveDirection);
        UpdateCrouchHeight();
    }

    private void HandleNormalMovement(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        bool isSprinting = ReadSprintInput();

        float currentSpeed = walkSpeed;

        if (isCrouching)
        {
            currentSpeed = crouchSpeed;
        }
        else if (isSprinting && moveDirection.sqrMagnitude > 0.01f)
        {
            currentSpeed = sprintSpeed;
        }

        Vector3 finalMove = moveDirection * currentSpeed;
        finalMove.y = verticalVelocity.y;

        characterController.Move(finalMove * Time.deltaTime);
    }

    private void StartDodge(Vector3 moveDirection)
    {
        isDodging = true;
        dodgeTimer = dodgeDuration;
        dodgeCooldownTimer = dodgeCooldown;

        isCrouching = false;

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            dodgeDirection = moveDirection.normalized;
        }
        else
        {
            dodgeDirection = lastMoveDirection.normalized;
        }

        if (dodgeDirection.sqrMagnitude < 0.01f)
        {
            dodgeDirection = transform.forward;
        }

        transform.rotation = Quaternion.LookRotation(dodgeDirection);
    }

    private void HandleDodge()
    {
        dodgeTimer -= Time.deltaTime;

        Vector3 dodgeMove = dodgeDirection * dodgeSpeed;
        dodgeMove.y = verticalVelocity.y;

        characterController.Move(dodgeMove * Time.deltaTime);

        if (dodgeTimer <= 0f)
        {
            isDodging = false;
        }
    }

    private bool CanDodge()
    {
        return characterController.isGrounded
               && !isDodging
               && !isCrouching
               && dodgeCooldownTimer <= 0f;
    }

    private void UpdateCooldowns()
    {
        if (dodgeCooldownTimer > 0f)
        {
            dodgeCooldownTimer -= Time.deltaTime;
        }
    }

    private void UpdateGravity()
    {
        if (characterController.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        verticalVelocity.y += gravity * Time.deltaTime;
    }

    private void UpdateCrouchInput()
    {
        if (ReadCrouchPressed() && characterController.isGrounded && !isDodging)
        {
            isCrouching = !isCrouching;
        }
    }

    private void UpdateCrouchHeight()
    {
        float targetHeight = isCrouching ? crouchingHeight : standingHeight;

        characterController.height = Mathf.Lerp(
            characterController.height,
            targetHeight,
            crouchTransitionSpeed * Time.deltaTime
        );

        float centerY = (characterController.height - standingHeight) / 2f;

        characterController.center = new Vector3(
            0f,
            centerY,
            0f
        );
    }

    private Vector2 ReadMoveInput()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed) input.x += 1f;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            input += gamepad.leftStick.ReadValue();
        }

        if (input.magnitude > 1f)
        {
            input.Normalize();
        }

        return input;
    }

    private bool ReadSprintInput()
    {
        bool sprintPressed = false;

        if (Keyboard.current != null)
        {
            sprintPressed = Keyboard.current.leftShiftKey.isPressed;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            sprintPressed = sprintPressed
                            || gamepad.leftStickButton.isPressed
                            || gamepad.leftShoulder.isPressed;
        }

        return sprintPressed;
    }

    private bool ReadDodgePressed()
    {
        bool dodgePressed = false;

        if (Keyboard.current != null)
        {
            dodgePressed = Keyboard.current.leftCtrlKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            dodgePressed = dodgePressed
                           || gamepad.buttonEast.wasPressedThisFrame
                           || gamepad.rightShoulder.wasPressedThisFrame;
        }

        return dodgePressed;
    }

    private bool ReadCrouchPressed()
    {
        bool crouchPressed = false;

        if (Keyboard.current != null)
        {
            crouchPressed = Keyboard.current.cKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            crouchPressed = crouchPressed
                            || gamepad.rightStickButton.wasPressedThisFrame;
        }

        return crouchPressed;
    }

    private Gamepad GetActiveGamepad()
    {
        if (Gamepad.current != null)
        {
            return Gamepad.current;
        }

        if (Gamepad.all.Count > 0)
        {
            return Gamepad.all[0];
        }

        return null;
    }

    private Vector3 GetCameraRelativeDirection(Vector2 moveInput)
    {
        if (cameraTransform == null)
        {
            return new Vector3(moveInput.x, 0f, moveInput.y);
        }

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDirection = cameraForward * moveInput.y + cameraRight * moveInput.x;

        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
        }

        return moveDirection;
    }
}