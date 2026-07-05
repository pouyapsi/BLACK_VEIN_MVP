using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVaultController : MonoBehaviour
{
    [Header("References")]
    public CharacterController characterController;
    public PlayerMovementController movementController;
    public PlayerWeaponController weaponController;
    public PlayerHUDController hudController;

    [Header("Detection")]
    public float vaultSearchRadius = 2.2f;
    public float searchHeightOffset = 0.8f;

    [Header("Default Vault")]
    public float defaultVaultHeight = 0.65f;
    public float defaultVaultDuration = 0.5f;

    [Header("Messages")]
    public string cannotVaultMessage = "Can't get over that.";
    public float messageDuration = 1.5f;

    private bool isVaulting;

    private void Awake()
    {
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }

        if (movementController == null)
        {
            movementController = GetComponent<PlayerMovementController>();
        }

        if (weaponController == null)
        {
            weaponController = GetComponent<PlayerWeaponController>();
        }
    }

    private void Update()
    {
        if (isVaulting)
        {
            return;
        }

        if (ReadVaultPressed())
        {
            TryVault();
        }
    }

    private void TryVault()
    {
        VaultObstacle vaultObstacle = FindClosestVaultObstacle();

        if (vaultObstacle == null)
        {
            return;
        }

        if (!vaultObstacle.shivaCanVault)
        {
            ShowMessage(cannotVaultMessage);
            return;
        }

        Vector3 startPosition = transform.position;
        Vector3 endPosition = vaultObstacle.GetLandingPosition(startPosition);
        endPosition.y = startPosition.y;

        float distanceToLanding = Vector3.Distance(startPosition, endPosition);

        if (distanceToLanding < 0.75f)
        {
            ShowMessage(cannotVaultMessage);
            return;
        }

        float vaultHeight = vaultObstacle.vaultHeight > 0f ? vaultObstacle.vaultHeight : defaultVaultHeight;
        float vaultDuration = vaultObstacle.vaultDuration > 0f ? vaultObstacle.vaultDuration : defaultVaultDuration;

        StartCoroutine(VaultRoutine(startPosition, endPosition, vaultHeight, vaultDuration));
    }

    private VaultObstacle FindClosestVaultObstacle()
    {
        Vector3 searchCenter = transform.position + Vector3.up * searchHeightOffset;

        Collider[] hits = Physics.OverlapSphere(
            searchCenter,
            vaultSearchRadius,
            ~0,
            QueryTriggerInteraction.Collide
        );

        VaultObstacle closestObstacle = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            VaultObstacle vaultObstacle = hit.GetComponentInParent<VaultObstacle>();

            if (vaultObstacle == null)
            {
                continue;
            }

            float distance = Vector3.Distance(transform.position, vaultObstacle.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObstacle = vaultObstacle;
            }
        }

        return closestObstacle;
    }

    private IEnumerator VaultRoutine(Vector3 startPosition, Vector3 endPosition, float vaultHeight, float duration)
    {
        isVaulting = true;

        if (movementController != null)
        {
            movementController.enabled = false;
        }

        if (weaponController != null)
        {
            weaponController.enabled = false;
        }

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);

            Vector3 horizontalPosition = Vector3.Lerp(startPosition, endPosition, t);
            float heightOffset = Mathf.Sin(t * Mathf.PI) * vaultHeight;

            transform.position = horizontalPosition + Vector3.up * heightOffset;

            yield return null;
        }

        transform.position = endPosition;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        if (movementController != null)
        {
            movementController.enabled = true;
        }

        if (weaponController != null)
        {
            weaponController.enabled = true;
        }

        isVaulting = false;

        Debug.Log("Shiva vaulted over obstacle.");
    }

    private void ShowMessage(string message)
    {
        if (hudController != null)
        {
            hudController.ShowSystemMessage(message, messageDuration);
        }
    }

    private bool ReadVaultPressed()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.spaceKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            pressed = pressed || gamepad.buttonSouth.wasPressedThisFrame;
        }

        return pressed;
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
}