using UnityEngine;
using UnityEngine.InputSystem;

public class AmmoPickup : MonoBehaviour
{
    [Header("Ammo")]
    public int ammoAmount = 12;

    [Header("References")]
    public PlayerHUDController hudController;

    [Header("Messages")]
    public string interactionPrompt = "Press E / A to PICK UP AMMO";
    public string pickupMessage = "AMMO ACQUIRED";

    private PlayerWeaponController playerWeapon;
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
        PlayerWeaponController weapon = other.GetComponentInParent<PlayerWeaponController>();

        if (weapon == null)
        {
            return;
        }

        playerWeapon = weapon;
        playerInRange = true;

        if (hudController != null)
        {
            hudController.ShowInteractionPrompt(interactionPrompt);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerWeaponController weapon = other.GetComponentInParent<PlayerWeaponController>();

        if (weapon == null)
        {
            return;
        }

        playerWeapon = null;
        playerInRange = false;

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
        }
    }

    private void PickUp()
    {
        if (playerWeapon == null)
        {
            return;
        }

        pickedUp = true;

        playerWeapon.AddReserveAmmo(ammoAmount);

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
            hudController.ShowSystemMessage(pickupMessage, 2f);
        }

        Debug.Log("Ammo pickup collected: " + ammoAmount);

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