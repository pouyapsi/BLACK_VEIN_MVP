using UnityEngine;
using UnityEngine.InputSystem;

public class KeycardPickup : MonoBehaviour
{
    [Header("Key Item")]
    public string keyItemId = "DowntownGateKeycard";
    public string displayName = "Downtown Gate Keycard";

    [Header("References")]
    public PlayerHUDController hudController;
    public ObjectiveManager objectiveManager;

    [Header("Messages")]
    public string interactionPrompt = "Press E / A to PICK UP";
    public string pickupMessage = "KEYCARD ACQUIRED";

    private PlayerInventoryController playerInventory;
    private bool playerInRange;
    private bool pickedUp;

    private void Update()
    {
        if (!playerInRange || pickedUp)
        {
            return;
        }

        if (ReadInteractPressed())
        {
            PickUp();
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

        if (hudController != null)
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

        playerInRange = false;
        playerInventory = null;

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
        }
    }

    private void PickUp()
    {
        if (playerInventory == null)
        {
            return;
        }

        pickedUp = true;

        playerInventory.AddKeyItem(keyItemId);

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
            hudController.ShowSystemMessage(pickupMessage, 2f);
        }

        if (objectiveManager != null)
        {
            objectiveManager.OnKeycardAcquired();
        }

        Debug.Log(displayName + " picked up.");

        gameObject.SetActive(false);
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