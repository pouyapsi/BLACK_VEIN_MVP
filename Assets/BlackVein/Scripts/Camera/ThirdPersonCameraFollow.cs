using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow Settings")]
    public float distance = 6f;
    public float height = 2.8f;
    public float lookHeight = 1.2f;
    public float smoothTime = 0.08f;

    [Header("Rotation Settings")]
    public float mouseSensitivity = 0.15f;
    public float gamepadSensitivity = 120f;
    public float minPitch = -15f;
    public float maxPitch = 55f;

    private float yaw;
    private float pitch = 20f;
    private Vector3 currentVelocity;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        ReadCameraInput();

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 cameraOffset = rotation * new Vector3(0f, 0f, -distance);
        Vector3 desiredPosition = target.position + Vector3.up * height + cameraOffset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
        );

        Vector3 lookTarget = target.position + Vector3.up * lookHeight;
        transform.LookAt(lookTarget);
    }

    private void ReadCameraInput()
    {
        Vector2 lookInput = Vector2.zero;

        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            lookInput += Mouse.current.delta.ReadValue() * mouseSensitivity;
        }

        if (Gamepad.current != null)
        {
            lookInput += Gamepad.current.rightStick.ReadValue() * gamepadSensitivity * Time.deltaTime;
        }

        yaw += lookInput.x;
        pitch -= lookInput.y;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }
}