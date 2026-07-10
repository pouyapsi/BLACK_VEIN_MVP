using UnityEngine;
using UnityEngine.InputSystem;

public class HealingItemPickup : MonoBehaviour
{
    [Header("Item")]
    public SurvivalItemType itemType = SurvivalItemType.Bandage;
    public int amount = 1;

    [Header("Save Persistence")]
    public SavablePickupItem savablePickup;

    [Header("References")]
    public PlayerHUDController hudController;

    [Header("Messages")]
    public string interactionPrompt = "";

    private PlayerHealingItemController playerInventory;
    private bool playerInRange;
    private bool pickedUp;

    private void Awake()
    {
        if (savablePickup == null)
        {
            savablePickup = GetComponent<SavablePickupItem>();
        }
    }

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
        PlayerHealingItemController inventory = other.GetComponentInParent<PlayerHealingItemController>();

        if (inventory == null)
        {
            return;
        }

        playerInventory = inventory;
        playerInRange = true;

        if (hudController != null)
        {
            hudController.ShowInteractionPrompt(GetPromptText());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerHealingItemController inventory = other.GetComponentInParent<PlayerHealingItemController>();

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

    private void PickUp()
    {
        if (playerInventory == null)
        {
            return;
        }

        bool added = playerInventory.AddItem(itemType, amount);

        if (!added)
        {
            return;
        }

        pickedUp = true;

        if (savablePickup != null)
        {
            savablePickup.MarkCollected();
        }

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
        }

        gameObject.SetActive(false);
    }

    private string GetPromptText()
    {
        if (!string.IsNullOrWhiteSpace(interactionPrompt))
        {
            return interactionPrompt;
        }

        return "Press E / A to grab " + PlayerHealingItemController.GetDisplayName(itemType);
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
