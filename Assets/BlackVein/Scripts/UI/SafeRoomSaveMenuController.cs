using UnityEngine;
using UnityEngine.InputSystem;

public class SafeRoomSaveMenuController : MonoBehaviour
{
    [Header("References")]
    public GameObject menuRoot;
    public PlayerSafeRoomState playerSafeRoomState;
    public SaveGameManager saveGameManager;
    public SaveSlotListController saveSlotListController;
    public PlayerHUDController hudController;

    [Header("Messages")]
    public string notInSafeRoomMessage = "Find a safe room first.";
    public string saveSystemNotReadyMessage = "Save system isn't ready.";

    private bool isOpen;
    private float inputLockTimer;

    private void Start()
    {
        CloseMenu();
    }

    private void Update()
    {
        if (!isOpen)
        {
            return;
        }

        if (inputLockTimer > 0f)
        {
            inputLockTimer -= Time.unscaledDeltaTime;
            return;
        }

        HandleKeyboardInput();
        HandleGamepadInput();
    }

    public void OpenMenu()
    {
        if (playerSafeRoomState != null && !playerSafeRoomState.IsInSafeRoom)
        {
            ShowMessage(notInSafeRoomMessage, 1.5f);
            return;
        }

        isOpen = true;
        inputLockTimer = 0.2f;

        if (menuRoot != null)
        {
            menuRoot.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void CloseMenu()
    {
        isOpen = false;

        if (menuRoot != null)
        {
            menuRoot.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void QuickSave()
    {
        if (saveGameManager == null)
        {
            ShowMessage(saveSystemNotReadyMessage, 2f);
            CloseMenu();
            return;
        }

        CloseMenu();
        saveGameManager.QuickSave();
    }

    public void OpenSaveList()
    {
        if (saveSlotListController == null)
        {
            ShowMessage(saveSystemNotReadyMessage, 2f);
            CloseMenu();
            return;
        }

        CloseMenu();
        saveSlotListController.OpenForSave();
    }

    public void OpenLoadList()
    {
        if (saveSlotListController == null)
        {
            ShowMessage(saveSystemNotReadyMessage, 2f);
            CloseMenu();
            return;
        }

        CloseMenu();
        saveSlotListController.OpenForLoad();
    }

    private void HandleKeyboardInput()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            QuickSave();
            return;
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            OpenSaveList();
            return;
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            OpenLoadList();
            return;
        }

        if (Keyboard.current.digit4Key.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseMenu();
        }
    }

    private void HandleGamepadInput()
    {
        Gamepad gamepad = GetActiveGamepad();

        if (gamepad == null)
        {
            return;
        }

        if (gamepad.buttonSouth.wasPressedThisFrame)
        {
            QuickSave();
            return;
        }

        if (gamepad.buttonWest.wasPressedThisFrame)
        {
            OpenSaveList();
            return;
        }

        if (gamepad.buttonNorth.wasPressedThisFrame)
        {
            OpenLoadList();
            return;
        }

        if (gamepad.buttonEast.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame)
        {
            CloseMenu();
        }
    }

    private void ShowMessage(string message, float duration)
    {
        if (hudController != null)
        {
            hudController.ShowSystemMessage(message, duration);
        }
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