using UnityEngine;
using UnityEngine.InputSystem;

public class SaveTerminal : MonoBehaviour
{
    [Header("References")]
    public SafeRoomSaveMenuController saveMenuController;
    public PlayerHUDController hudController;

    [Header("Messages")]
    public string interactionPrompt = "Press E / A to use save console";

    private bool playerInRange;

    private void Update()
    {
        if (!playerInRange)
        {
            return;
        }

        if (ReadInteractPressed())
        {
            OpenSaveMenu();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerSafeRoomState playerSafeRoomState = other.GetComponentInParent<PlayerSafeRoomState>();

        if (playerSafeRoomState == null)
        {
            return;
        }

        playerInRange = true;

        if (hudController != null)
        {
            hudController.ShowInteractionPrompt(interactionPrompt);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerSafeRoomState playerSafeRoomState = other.GetComponentInParent<PlayerSafeRoomState>();

        if (playerSafeRoomState == null)
        {
            return;
        }

        playerInRange = false;

        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
        }
    }

    private void OpenSaveMenu()
    {
        if (hudController != null)
        {
            hudController.HideInteractionPrompt();
        }

        if (saveMenuController != null)
        {
            saveMenuController.OpenMenu();
        }
        else
        {
            Debug.LogWarning("SaveTerminal: Save Menu Controller is not assigned.");
        }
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