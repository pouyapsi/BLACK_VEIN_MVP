using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealingItemController : MonoBehaviour
{
    [Header("References")]
    public PlayerHealthController playerHealth;
    public PlayerHUDController hudController;
    public GameplayHealingFeedbackController gameplayFeedback;

    [Header("Temporary Test Hotkeys")]
    public bool enableTemporaryTestHotkeys = true;

    [Header("Healing Item Counts")]
    public int bandageCount = 0;
    public int firstAidKitCount = 0;
    public int medKitCount = 0;

    [Header("Crafting Material Counts")]
    public int herbCount = 0;
    public int clothCount = 0;
    public int alcoholCount = 0;

    [Header("Carry Limits")]
    public int maxBandageCount = 5;
    public int maxFirstAidKitCount = 3;
    public int maxMedKitCount = 1;
    public int maxHerbCount = 6;
    public int maxClothCount = 6;
    public int maxAlcoholCount = 4;

    [Header("Healing Percent")]
    [Range(0.05f, 1f)] public float bandageHealPercent = 0.25f;
    [Range(0.05f, 1f)] public float firstAidKitHealPercent = 0.50f;

    [Header("Messages")]
    public string fullHealthMessage = "I'm already fine.";
    public string noHealingItemMessage = "No healing items left.";

    public int firstAidCount
    {
        get { return firstAidKitCount; }
        set { firstAidKitCount = Mathf.Clamp(value, 0, maxFirstAidKitCount); }
    }

    public int maxFirstAidCount
    {
        get { return maxFirstAidKitCount; }
    }

    private void Awake()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealthController>();
        }

        if (gameplayFeedback == null)
        {
            gameplayFeedback = GetComponent<GameplayHealingFeedbackController>();
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        if (ReadQuickHealPressed())
        {
            UseBestHealingItem(true);
        }

        if (enableTemporaryTestHotkeys)
        {
            HandleTemporaryTestHotkeys();
        }
    }

    private void HandleTemporaryTestHotkeys()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            ShowInventorySummary();
        }

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            CraftItem(SurvivalItemType.Bandage);
        }

        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            CraftItem(SurvivalItemType.FirstAidKit);
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            CraftItem(SurvivalItemType.MedKit);
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            UseHealingItem(SurvivalItemType.Bandage, false);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            UseHealingItem(SurvivalItemType.FirstAidKit, false);
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            UseHealingItem(SurvivalItemType.MedKit, false);
        }
    }

    public bool AddItem(SurvivalItemType itemType, int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        int current = GetItemCount(itemType);
        int max = GetMaxCount(itemType);

        if (current >= max)
        {
            ShowMessage("Can't carry more " + GetDisplayName(itemType) + ".");
            return false;
        }

        int newCount = Mathf.Clamp(current + amount, 0, max);
        SetItemCount(itemType, newCount);

        ShowMessage("Got " + GetDisplayName(itemType) + ". " + GetDisplayName(itemType) + ": " + newCount);
        Debug.Log("Added item: " + itemType + " Count = " + newCount);

        return true;
    }

    public bool AddFirstAid(int amount)
    {
        return AddItem(SurvivalItemType.FirstAidKit, amount);
    }

    public void UseFirstAid()
    {
        UseHealingItem(SurvivalItemType.FirstAidKit, true);
    }

    public bool UseBestHealingItem(bool gameplayUse)
    {
        if (playerHealth == null || playerHealth.IsDead)
        {
            return false;
        }

        if (playerHealth.currentHealth >= playerHealth.maxHealth)
        {
            ShowMessage(fullHealthMessage);
            return false;
        }

        int missingHealth = playerHealth.maxHealth - playerHealth.currentHealth;

        if (missingHealth <= Mathf.CeilToInt(playerHealth.maxHealth * 0.30f))
        {
            if (bandageCount > 0) return UseHealingItem(SurvivalItemType.Bandage, gameplayUse);
            if (firstAidKitCount > 0) return UseHealingItem(SurvivalItemType.FirstAidKit, gameplayUse);
            if (medKitCount > 0) return UseHealingItem(SurvivalItemType.MedKit, gameplayUse);
        }
        else if (missingHealth <= Mathf.CeilToInt(playerHealth.maxHealth * 0.60f))
        {
            if (firstAidKitCount > 0) return UseHealingItem(SurvivalItemType.FirstAidKit, gameplayUse);
            if (bandageCount > 0) return UseHealingItem(SurvivalItemType.Bandage, gameplayUse);
            if (medKitCount > 0) return UseHealingItem(SurvivalItemType.MedKit, gameplayUse);
        }
        else
        {
            if (medKitCount > 0) return UseHealingItem(SurvivalItemType.MedKit, gameplayUse);
            if (firstAidKitCount > 0) return UseHealingItem(SurvivalItemType.FirstAidKit, gameplayUse);
            if (bandageCount > 0) return UseHealingItem(SurvivalItemType.Bandage, gameplayUse);
        }

        ShowMessage(noHealingItemMessage);
        return false;
    }

    public bool UseHealingItem(SurvivalItemType itemType, bool gameplayUse)
    {
        if (playerHealth == null || playerHealth.IsDead)
        {
            return false;
        }

        if (!IsHealingItem(itemType))
        {
            ShowMessage(GetDisplayName(itemType) + " can't be used for healing.");
            return false;
        }

        if (playerHealth.currentHealth >= playerHealth.maxHealth)
        {
            ShowMessage(fullHealthMessage);
            return false;
        }

        int currentCount = GetItemCount(itemType);

        if (currentCount <= 0)
        {
            ShowMessage("No " + GetDisplayName(itemType) + " left.");
            return false;
        }

        SetItemCount(itemType, currentCount - 1);

        playerHealth.currentHealth += GetHealAmount(itemType);

        if (playerHealth.currentHealth > playerHealth.maxHealth)
        {
            playerHealth.currentHealth = playerHealth.maxHealth;
        }

        if (gameplayUse && gameplayFeedback != null)
        {
            gameplayFeedback.PlayFeedback(itemType);
        }

        string message = "Used " + GetDisplayName(itemType) + ". HP: " + playerHealth.currentHealth;

        if (gameplayUse)
        {
            message += " [" + GetGameplayUseDescription(itemType) + "]";
        }

        ShowMessage(message);
        Debug.Log("Used healing item: " + itemType + " HP = " + playerHealth.currentHealth);

        return true;
    }

    public bool CraftItem(SurvivalItemType targetItem)
    {
        if (!IsHealingItem(targetItem))
        {
            ShowMessage("Can't craft that item.");
            return false;
        }

        if (GetItemCount(targetItem) >= GetMaxCount(targetItem))
        {
            ShowMessage("Can't carry more " + GetDisplayName(targetItem) + ".");
            return false;
        }

        if (!CanCraft(targetItem))
        {
            ShowMessage("Need: " + GetRecipeText(targetItem));
            return false;
        }

        ConsumeRecipeMaterials(targetItem);
        SetItemCount(targetItem, GetItemCount(targetItem) + 1);

        ShowMessage("Crafted " + GetDisplayName(targetItem) + ".");
        Debug.Log("Crafted item: " + targetItem);

        return true;
    }

    public bool CanCraft(SurvivalItemType targetItem)
    {
        switch (targetItem)
        {
            case SurvivalItemType.Bandage:
                return herbCount >= 1 && clothCount >= 1;

            case SurvivalItemType.FirstAidKit:
                return herbCount >= 1 && clothCount >= 1 && alcoholCount >= 1;

            case SurvivalItemType.MedKit:
                return herbCount >= 2 && clothCount >= 1 && alcoholCount >= 1;

            default:
                return false;
        }
    }

    private void ConsumeRecipeMaterials(SurvivalItemType targetItem)
    {
        switch (targetItem)
        {
            case SurvivalItemType.Bandage:
                herbCount -= 1;
                clothCount -= 1;
                break;

            case SurvivalItemType.FirstAidKit:
                herbCount -= 1;
                clothCount -= 1;
                alcoholCount -= 1;
                break;

            case SurvivalItemType.MedKit:
                herbCount -= 2;
                clothCount -= 1;
                alcoholCount -= 1;
                break;
        }

        herbCount = Mathf.Clamp(herbCount, 0, maxHerbCount);
        clothCount = Mathf.Clamp(clothCount, 0, maxClothCount);
        alcoholCount = Mathf.Clamp(alcoholCount, 0, maxAlcoholCount);
    }

    public int GetItemCount(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return bandageCount;

            case SurvivalItemType.FirstAidKit:
                return firstAidKitCount;

            case SurvivalItemType.MedKit:
                return medKitCount;

            case SurvivalItemType.Herb:
                return herbCount;

            case SurvivalItemType.Cloth:
                return clothCount;

            case SurvivalItemType.Alcohol:
                return alcoholCount;

            default:
                return 0;
        }
    }

    public void SetItemCount(SurvivalItemType itemType, int count)
    {
        int safeCount = Mathf.Clamp(count, 0, GetMaxCount(itemType));

        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                bandageCount = safeCount;
                break;

            case SurvivalItemType.FirstAidKit:
                firstAidKitCount = safeCount;
                break;

            case SurvivalItemType.MedKit:
                medKitCount = safeCount;
                break;

            case SurvivalItemType.Herb:
                herbCount = safeCount;
                break;

            case SurvivalItemType.Cloth:
                clothCount = safeCount;
                break;

            case SurvivalItemType.Alcohol:
                alcoholCount = safeCount;
                break;
        }
    }

    public int GetMaxCount(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return maxBandageCount;

            case SurvivalItemType.FirstAidKit:
                return maxFirstAidKitCount;

            case SurvivalItemType.MedKit:
                return maxMedKitCount;

            case SurvivalItemType.Herb:
                return maxHerbCount;

            case SurvivalItemType.Cloth:
                return maxClothCount;

            case SurvivalItemType.Alcohol:
                return maxAlcoholCount;

            default:
                return 0;
        }
    }

    private int GetHealAmount(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return Mathf.CeilToInt(playerHealth.maxHealth * bandageHealPercent);

            case SurvivalItemType.FirstAidKit:
                return Mathf.CeilToInt(playerHealth.maxHealth * firstAidKitHealPercent);

            case SurvivalItemType.MedKit:
                return playerHealth.maxHealth;

            default:
                return 0;
        }
    }

    private bool IsHealingItem(SurvivalItemType itemType)
    {
        return itemType == SurvivalItemType.Bandage ||
               itemType == SurvivalItemType.FirstAidKit ||
               itemType == SurvivalItemType.MedKit;
    }

    public string GetRecipeText(SurvivalItemType targetItem)
    {
        switch (targetItem)
        {
            case SurvivalItemType.Bandage:
                return "Herb x1, Cloth x1";

            case SurvivalItemType.FirstAidKit:
                return "Herb x1, Cloth x1, Alcohol x1";

            case SurvivalItemType.MedKit:
                return "Herb x2, Cloth x1, Alcohol x1";

            default:
                return "Unknown recipe";
        }
    }

    private string GetGameplayUseDescription(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return "Bandaging wound";

            case SurvivalItemType.FirstAidKit:
                return "Using first aid";

            case SurvivalItemType.MedKit:
                return "Full treatment";

            default:
                return "Using item";
        }
    }

    public string GetInventorySummaryText()
    {
        return
            "Backpack\n\n" +
            "1. Bandage: " + bandageCount + "\n" +
            "2. First Aid Kit: " + firstAidKitCount + "\n" +
            "3. Med Kit: " + medKitCount + "\n\n" +
            "Materials\n" +
            "Herb: " + herbCount + "\n" +
            "Cloth: " + clothCount + "\n" +
            "Alcohol: " + alcoholCount + "\n\n" +
            "Craft\n" +
            "B. Bandage (" + GetRecipeText(SurvivalItemType.Bandage) + ")\n" +
            "N. First Aid Kit (" + GetRecipeText(SurvivalItemType.FirstAidKit) + ")\n" +
            "M. Med Kit (" + GetRecipeText(SurvivalItemType.MedKit) + ")\n\n" +
            "ESC / B = Close";
    }

    public void ShowInventorySummary()
    {
        string message =
            "Backpack | " +
            "Bandage: " + bandageCount +
            " | First Aid: " + firstAidKitCount +
            " | Med Kit: " + medKitCount +
            " | Herb: " + herbCount +
            " | Cloth: " + clothCount +
            " | Alcohol: " + alcoholCount;

        ShowMessage(message);
        Debug.Log(message);
    }

    public static string GetDisplayName(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return "Bandage";

            case SurvivalItemType.FirstAidKit:
                return "First Aid Kit";

            case SurvivalItemType.MedKit:
                return "Med Kit";

            case SurvivalItemType.Herb:
                return "Herb";

            case SurvivalItemType.Cloth:
                return "Cloth";

            case SurvivalItemType.Alcohol:
                return "Alcohol";

            default:
                return itemType.ToString();
        }
    }

    private void ShowMessage(string message)
    {
        if (hudController != null)
        {
            hudController.ShowSystemMessage(message, 2f);
        }
    }

    private bool ReadQuickHealPressed()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.hKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            pressed = pressed || gamepad.dpad.up.wasPressedThisFrame;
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
