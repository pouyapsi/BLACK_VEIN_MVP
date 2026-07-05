using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public enum SaveSlotListMode
{
    Save,
    Load
}

public class SaveSlotListController : MonoBehaviour
{
    [Header("References")]
    public GameObject listRoot;
    public TMP_Text listText;
    public SaveGameManager saveGameManager;
    public PlayerHUDController hudController;

    [Header("Text")]
    public string noSavesText = "No saves yet.";
    public string saveTitle = "SAVE";
    public string loadTitle = "LOAD";

    private SaveSlotListMode currentMode;
    private List<SaveSlotSummary> currentSlots = new List<SaveSlotSummary>();
    private bool isOpen;
    private int selectedIndex;
    private float inputLockTimer;

    private void Start()
    {
        Close();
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

    public void OpenForSave()
    {
        currentMode = SaveSlotListMode.Save;
        selectedIndex = 0;
        Open();
    }

    public void OpenForLoad()
    {
        currentMode = SaveSlotListMode.Load;
        selectedIndex = 0;
        Open();
    }

    public void Close()
    {
        isOpen = false;

        if (listRoot != null)
        {
            listRoot.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void Open()
    {
        if (saveGameManager == null)
        {
            ShowMessage("Save system isn't ready.");
            return;
        }

        currentSlots = saveGameManager.GetSaveSlots();

        if (currentSlots == null)
        {
            currentSlots = new List<SaveSlotSummary>();
        }

        isOpen = true;
        inputLockTimer = 0.2f;

        if (listRoot != null)
        {
            listRoot.SetActive(true);
        }

        Time.timeScale = 0f;

        RefreshText();
    }

    private void HandleKeyboardInput()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame)
        {
            ConfirmSelection();
            return;
        }

        if (currentMode == SaveSlotListMode.Save && Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            selectedIndex = 0;
            ConfirmSelection();
            return;
        }

        CheckNumberKey(1, Keyboard.current.digit1Key.wasPressedThisFrame);
        CheckNumberKey(2, Keyboard.current.digit2Key.wasPressedThisFrame);
        CheckNumberKey(3, Keyboard.current.digit3Key.wasPressedThisFrame);
        CheckNumberKey(4, Keyboard.current.digit4Key.wasPressedThisFrame);
        CheckNumberKey(5, Keyboard.current.digit5Key.wasPressedThisFrame);
        CheckNumberKey(6, Keyboard.current.digit6Key.wasPressedThisFrame);
        CheckNumberKey(7, Keyboard.current.digit7Key.wasPressedThisFrame);
        CheckNumberKey(8, Keyboard.current.digit8Key.wasPressedThisFrame);
        CheckNumberKey(9, Keyboard.current.digit9Key.wasPressedThisFrame);
    }

    private void HandleGamepadInput()
    {
        Gamepad gamepad = GetActiveGamepad();

        if (gamepad == null)
        {
            return;
        }

        if (gamepad.buttonEast.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (gamepad.dpad.up.wasPressedThisFrame || gamepad.leftStick.up.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }

        if (gamepad.dpad.down.wasPressedThisFrame || gamepad.leftStick.down.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

        if (gamepad.buttonSouth.wasPressedThisFrame)
        {
            ConfirmSelection();
        }
    }

    private void CheckNumberKey(int number, bool pressed)
    {
        if (!pressed)
        {
            return;
        }

        if (currentMode == SaveSlotListMode.Save)
        {
            if (number <= currentSlots.Count)
            {
                selectedIndex = number;
                ConfirmSelection();
            }

            return;
        }

        int loadIndex = number - 1;

        if (loadIndex >= 0 && loadIndex < currentSlots.Count)
        {
            selectedIndex = loadIndex;
            ConfirmSelection();
        }
    }

    private void MoveSelection(int direction)
    {
        int maxIndex = GetMaxSelectionIndex();

        if (maxIndex < 0)
        {
            return;
        }

        selectedIndex += direction;

        if (selectedIndex < 0)
        {
            selectedIndex = maxIndex;
        }

        if (selectedIndex > maxIndex)
        {
            selectedIndex = 0;
        }

        RefreshText();
    }

    private int GetMaxSelectionIndex()
    {
        if (currentMode == SaveSlotListMode.Save)
        {
            return currentSlots.Count;
        }

        return currentSlots.Count - 1;
    }

    private void ConfirmSelection()
    {
        if (saveGameManager == null)
        {
            ShowMessage("Save system isn't ready.");
            Close();
            return;
        }

        if (currentMode == SaveSlotListMode.Save)
        {
            ConfirmSaveSelection();
            return;
        }

        ConfirmLoadSelection();
    }

    private void ConfirmSaveSelection()
    {
        if (selectedIndex == 0)
        {
            Close();
            saveGameManager.SaveNew();
            return;
        }

        int slotIndex = selectedIndex - 1;

        if (slotIndex < 0 || slotIndex >= currentSlots.Count)
        {
            ShowMessage("Pick a save slot.");
            return;
        }

        string saveId = currentSlots[slotIndex].saveId;

        Close();
        saveGameManager.OverwriteSave(saveId);
    }

    private void ConfirmLoadSelection()
    {
        if (currentSlots.Count <= 0)
        {
            ShowMessage("No saves yet.");
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= currentSlots.Count)
        {
            ShowMessage("Pick a save slot.");
            return;
        }

        string saveId = currentSlots[selectedIndex].saveId;

        Close();
        saveGameManager.LoadSave(saveId);
    }

    private void RefreshText()
    {
        if (listText == null)
        {
            return;
        }

        string title = currentMode == SaveSlotListMode.Save ? saveTitle : loadTitle;

        string text = title + "\n\n";

        if (currentMode == SaveSlotListMode.Save)
        {
            text += BuildLine(0, "0. NEW SAVE") + "\n";
        }

        if (currentSlots.Count <= 0)
        {
            text += "\n" + noSavesText + "\n";
        }
        else
        {
            for (int i = 0; i < currentSlots.Count; i++)
            {
                int displayNumber = currentMode == SaveSlotListMode.Save ? i + 1 : i + 1;
                int selectionIndex = currentMode == SaveSlotListMode.Save ? i + 1 : i;

                string line = displayNumber + ". " + FormatSlot(currentSlots[i]);
                text += BuildLine(selectionIndex, line) + "\n";
            }
        }

        text += "\nUP/DOWN. SELECT";
        text += "\nENTER / A. CONFIRM";
        text += "\nESC / B. BACK";

        listText.text = text;
    }

    private string BuildLine(int lineIndex, string line)
    {
        if (lineIndex == selectedIndex)
        {
            return "> " + line;
        }

        return "  " + line;
    }

    private string FormatSlot(SaveSlotSummary slot)
    {
        if (slot == null)
        {
            return "Unknown save";
        }

        string displayName = string.IsNullOrWhiteSpace(slot.displayName) ? "Save" : slot.displayName;
        string timeText = FormatUtcTime(slot.savedAtUtc);

        return displayName + " - " + timeText;
    }

    private string FormatUtcTime(string savedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(savedAtUtc))
        {
            return "Unknown time";
        }

        if (DateTime.TryParse(savedAtUtc, out DateTime parsedTime))
        {
            return parsedTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        }

        return savedAtUtc;
    }

    private void ShowMessage(string message)
    {
        if (hudController != null)
        {
            hudController.ShowSystemMessage(message, 2f);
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