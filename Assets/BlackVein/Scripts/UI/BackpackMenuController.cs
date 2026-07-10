using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BackpackMenuController : MonoBehaviour
{
    [Header("References")]
    public GameObject menuRoot;
    public TMP_Text menuText;
    public PlayerHealingItemController playerInventory;
    public PlayerHUDController hudController;

    [Header("Input")]
    public bool openWithIKey = true;
    public bool pauseGameWhileOpen = true;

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
            if (ReadOpenPressed())
            {
                OpenMenu();
            }

            return;
        }

        if (inputLockTimer > 0f)
        {
            inputLockTimer -= Time.unscaledDeltaTime;
            return;
        }

        HandleOpenMenuInput();
    }

    public void OpenMenu()
    {
        AutoFillReferences();

        isOpen = true;
        inputLockTimer = 0.15f;

        if (menuRoot != null)
        {
            menuRoot.SetActive(true);
        }

        if (pauseGameWhileOpen)
        {
            Time.timeScale = 0f;
        }

        RefreshMenu();
    }

    public void CloseMenu()
    {
        isOpen = false;

        if (menuRoot != null)
        {
            menuRoot.SetActive(false);
        }

        if (pauseGameWhileOpen)
        {
            Time.timeScale = 1f;
        }
    }

    public void RefreshMenu()
    {
        AutoFillReferences();

        if (menuText == null)
        {
            return;
        }

        if (playerInventory == null)
        {
            menuText.text = "Backpack not ready.";
            return;
        }

        menuText.text = playerInventory.GetInventorySummaryText();
    }

    private void HandleOpenMenuInput()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.iKey.wasPressedThisFrame)
            {
                CloseMenu();
                return;
            }

            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                UseItem(SurvivalItemType.Bandage);
                return;
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                UseItem(SurvivalItemType.FirstAidKit);
                return;
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                UseItem(SurvivalItemType.MedKit);
                return;
            }

            if (Keyboard.current.bKey.wasPressedThisFrame)
            {
                CraftItem(SurvivalItemType.Bandage);
                return;
            }

            if (Keyboard.current.nKey.wasPressedThisFrame)
            {
                CraftItem(SurvivalItemType.FirstAidKit);
                return;
            }

            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                CraftItem(SurvivalItemType.MedKit);
                return;
            }
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            if (gamepad.buttonEast.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame)
            {
                CloseMenu();
            }
        }
    }

    private void UseItem(SurvivalItemType type)
    {
        if (playerInventory == null)
        {
            return;
        }

        playerInventory.UseHealingItem(type, false);
        RefreshMenu();
    }

    private void CraftItem(SurvivalItemType type)
    {
        if (playerInventory == null)
        {
            return;
        }

        playerInventory.CraftItem(type);
        RefreshMenu();
    }

    private bool ReadOpenPressed()
    {
        if (!openWithIKey)
        {
            return false;
        }

        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            return true;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null && gamepad.selectButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void AutoFillReferences()
    {
        if (playerInventory == null)
        {
            GameObject player = GameObject.Find("PLAYER_Shiva");

            if (player != null)
            {
                playerInventory = player.GetComponent<PlayerHealingItemController>();
            }
        }

        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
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
