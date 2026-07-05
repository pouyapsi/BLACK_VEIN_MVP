using UnityEngine;
using UnityEngine.InputSystem;

public class LockedDoor : MonoBehaviour
{
    [Header("Required Key")]
    public string requiredKeyItemId = "DowntownGateKeycard";

    [Header("References")]
    public PlayerHUDController hudController;
    public ObjectiveManager objectiveManager;
    public MeshRenderer doorRenderer;
    public Collider blockingCollider;

    [Header("Messages")]
    public string interactionPrompt = "Press E / A to OPEN";
    public string lockedMessage = "KEYCARD REQUIRED";
    public string openedMessage = "DOOR UNLOCKED";

    private PlayerInventoryController playerInventory;
    private bool playerInRange;
    private bool isOpen;

    private void Awake()
    {
        if (doorRenderer == null)
        {
            doorRenderer = GetComponent<MeshRenderer>();
        }
    }

    private void Update()
    {
        if (!playerInRange || isOpen)
        {
            return;
        }

        if (ReadInteractPressed())
        {
            TryOpenDoor();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventoryController inventory = other.GetComponentInParent<PlayerInventoryController>();

        if (inventory == null)
        {
            return;
        }

        playerInventory = inventory;
        playerInRange = true;

        if (hudController != null && !isOpen)
        {
            hudController.ShowInteractionPrompt(interactionPrompt);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerInventoryController inventory = other.GetComponentInParent<PlayerInventoryController>();

        if (inventory == null)
        {
            return;
        }

        playerInventory = null;
        playerInRange = false;

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
        }
    }

    private void TryOpenDoor()
    {
        if (playerInventory == null)
        {
            return;
        }

        if (!playerInventory.HasKeyItem(requiredKeyItemId))
        {
            if (hudController != null)
            {
                hudController.ShowSystemMessage(lockedMessage, 2f);
            }

            Debug.Log("Door locked. Missing key item: " + requiredKeyItemId);
            return;
        }

        OpenDoor();
    }

    private void OpenDoor()
    {
        isOpen = true;

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
            hudController.ShowSystemMessage(openedMessage, 2f);
        }

        if (objectiveManager != null)
        {
            objectiveManager.OnDoorOpened();
        }

        if (blockingCollider != null)
        {
            blockingCollider.enabled = false;
        }

        if (doorRenderer != null)
        {
            doorRenderer.enabled = false;
        }

        Debug.Log("Door opened.");
    }

    private bool ReadInteractPressed()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.eKey.wasPressedThisFrame;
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