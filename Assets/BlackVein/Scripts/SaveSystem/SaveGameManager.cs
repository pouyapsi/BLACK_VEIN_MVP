using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveGameManager : MonoBehaviour
{
    [Header("References")]
    public Transform playerTransform;
    public CharacterController playerController;
    public PlayerHealthController playerHealth;
    public PlayerWeaponController playerWeapon;
    public PlayerHealingItemController playerHealing;
    public PlayerHUDController hudController;

    [Header("Fallback Data")]
    public string fallbackObjectiveText = "Find the Downtown Gate Keycard";

    [Header("Messages")]
    public string quickSavedMessage = "Quick saved.";
    public string savedMessage = "Saved.";
    public string saveUpdatedMessage = "Save updated.";
    public string loadedMessage = "Loaded.";
    public string noSaveFoundMessage = "No save found.";
    public string saveFailedMessage = "Save failed.";
    public string loadFailedMessage = "Load failed.";

    private SaveStorageService storageService;

    private void Awake()
    {
        storageService = new SaveStorageService();
        AutoFillMissingReferences();
    }

    private void AutoFillMissingReferences()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.Find("PLAYER_Shiva");
            if (player != null) playerTransform = player.transform;
        }

        if (playerTransform != null)
        {
            if (playerController == null) playerController = playerTransform.GetComponent<CharacterController>();
            if (playerHealth == null) playerHealth = playerTransform.GetComponent<PlayerHealthController>();
            if (playerWeapon == null) playerWeapon = playerTransform.GetComponent<PlayerWeaponController>();
            if (playerHealing == null) playerHealing = playerTransform.GetComponent<PlayerHealingItemController>();
        }

        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }
    }

    public void QuickSave()
    {
        try
        {
            SaveGameData data = BuildSaveData();
            storageService.QuickSave(data);
            ShowMessage(quickSavedMessage);
        }
        catch (Exception exception)
        {
            Debug.LogError("Quick Save failed: " + exception.Message);
            ShowMessage(saveFailedMessage);
        }
    }

    public void SaveNew()
    {
        try
        {
            SaveGameData data = BuildSaveData();
            storageService.SaveNewSlot(data);
            ShowMessage(savedMessage);
        }
        catch (Exception exception)
        {
            Debug.LogError("Save New failed: " + exception.Message);
            ShowMessage(saveFailedMessage);
        }
    }

    public void OverwriteSave(string saveId)
    {
        if (string.IsNullOrWhiteSpace(saveId))
        {
            SaveNew();
            return;
        }

        try
        {
            SaveGameData data = BuildSaveData();
            storageService.OverwriteSlot(saveId, data);
            ShowMessage(saveUpdatedMessage);
        }
        catch (Exception exception)
        {
            Debug.LogError("Overwrite Save failed: " + exception.Message);
            ShowMessage(saveFailedMessage);
        }
    }

    public void LoadSave(string saveId)
    {
        if (string.IsNullOrWhiteSpace(saveId))
        {
            ShowMessage(noSaveFoundMessage);
            return;
        }

        try
        {
            SaveGameData data = storageService.LoadSlot(saveId);
            if (data == null)
            {
                ShowMessage(noSaveFoundMessage);
                return;
            }

            ApplySaveData(data);
            ShowMessage(loadedMessage);
        }
        catch (Exception exception)
        {
            Debug.LogError("Load Save failed: " + exception.Message);
            ShowMessage(loadFailedMessage);
        }
    }

    public void LoadLastUsedSave()
    {
        try
        {
            SaveIndexData index = storageService.LoadIndex();

            if (index == null || string.IsNullOrWhiteSpace(index.lastUsedSaveId))
            {
                ShowMessage(noSaveFoundMessage);
                return;
            }

            LoadSave(index.lastUsedSaveId);
        }
        catch (Exception exception)
        {
            Debug.LogError("Load Last Used Save failed: " + exception.Message);
            ShowMessage(loadFailedMessage);
        }
    }

    public List<SaveSlotSummary> GetSaveSlots()
    {
        if (storageService == null) storageService = new SaveStorageService();
        return storageService.GetSaveSlots();
    }

    public bool HasAnySave()
    {
        if (storageService == null) storageService = new SaveStorageService();
        return storageService.HasAnySave();
    }

    private SaveGameData BuildSaveData()
    {
        AutoFillMissingReferences();

        SaveGameData data = new SaveGameData();

        data.sceneName = SceneManager.GetActiveScene().name;
        data.savedAtUtc = DateTime.UtcNow.ToString("o");
        data.lastObjective = fallbackObjectiveText;

        if (playerTransform != null)
        {
            data.SetPlayerPosition(playerTransform.position);
            data.SetPlayerRotationY(playerTransform.eulerAngles.y);
        }

        if (playerHealth != null)
        {
            data.playerHealth = playerHealth.currentHealth;
        }

        if (playerWeapon != null)
        {
            data.currentAmmo = playerWeapon.currentAmmo;
            data.reserveAmmo = playerWeapon.reserveAmmo;
        }

        if (playerHealing != null)
        {
            data.firstAidCount = playerHealing.firstAidKitCount;

            data.bandageCount = playerHealing.bandageCount;
            data.firstAidKitCount = playerHealing.firstAidKitCount;
            data.medKitCount = playerHealing.medKitCount;

            data.herbCount = playerHealing.herbCount;
            data.clothCount = playerHealing.clothCount;
            data.alcoholCount = playerHealing.alcoholCount;
        }

        SaveCollectedPickups(data);

        return data;
    }

    private void ApplySaveData(SaveGameData data)
    {
        AutoFillMissingReferences();
        if (data == null) return;

        ApplyCollectedPickups(data);

        if (playerController != null) playerController.enabled = false;

        if (playerTransform != null)
        {
            playerTransform.position = data.GetPlayerPosition();
            playerTransform.rotation = Quaternion.Euler(0f, data.playerRotationY, 0f);
        }

        if (playerController != null) playerController.enabled = true;

        if (playerHealth != null)
        {
            playerHealth.ReviveFull();
            playerHealth.currentHealth = Mathf.Clamp(data.playerHealth, 1, playerHealth.maxHealth);
        }

        if (playerWeapon != null)
        {
            playerWeapon.currentAmmo = Mathf.Max(0, data.currentAmmo);
            playerWeapon.reserveAmmo = Mathf.Max(0, data.reserveAmmo);
        }

        if (playerHealing != null)
        {
            playerHealing.bandageCount = Mathf.Clamp(data.bandageCount, 0, playerHealing.maxBandageCount);

            int loadedFirstAidKitCount = data.firstAidKitCount;
            if (loadedFirstAidKitCount <= 0 && data.firstAidCount > 0)
            {
                loadedFirstAidKitCount = data.firstAidCount;
            }

            playerHealing.firstAidKitCount = Mathf.Clamp(loadedFirstAidKitCount, 0, playerHealing.maxFirstAidKitCount);
            playerHealing.medKitCount = Mathf.Clamp(data.medKitCount, 0, playerHealing.maxMedKitCount);

            playerHealing.herbCount = Mathf.Clamp(data.herbCount, 0, playerHealing.maxHerbCount);
            playerHealing.clothCount = Mathf.Clamp(data.clothCount, 0, playerHealing.maxClothCount);
            playerHealing.alcoholCount = Mathf.Clamp(data.alcoholCount, 0, playerHealing.maxAlcoholCount);
        }

        ResetEnemiesAfterLoad();
    }

    private void SaveCollectedPickups(SaveGameData data)
    {
        if (data.collectedPickupIds == null) data.collectedPickupIds = new List<string>();
        data.collectedPickupIds.Clear();

        SavablePickupItem[] pickups = FindObjectsByType<SavablePickupItem>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        for (int i = 0; i < pickups.Length; i++)
        {
            if (pickups[i] == null) continue;

            if (pickups[i].isCollected && !string.IsNullOrWhiteSpace(pickups[i].pickupId))
            {
                if (!data.collectedPickupIds.Contains(pickups[i].pickupId))
                {
                    data.collectedPickupIds.Add(pickups[i].pickupId);
                }
            }
        }
    }

    private void ApplyCollectedPickups(SaveGameData data)
    {
        SavablePickupItem[] pickups = FindObjectsByType<SavablePickupItem>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        for (int i = 0; i < pickups.Length; i++)
        {
            if (pickups[i] == null) continue;

            bool collected = false;

            if (data.collectedPickupIds != null && !string.IsNullOrWhiteSpace(pickups[i].pickupId))
            {
                collected = data.collectedPickupIds.Contains(pickups[i].pickupId);
            }

            pickups[i].ApplyCollectedState(collected);
        }
    }

    private void ResetEnemiesAfterLoad()
    {
        BasicInfectedAI[] enemies = FindObjectsByType<BasicInfectedAI>(FindObjectsSortMode.None);

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null) continue;

            enemies[i].SendMessage("ResetToStartPosition", SendMessageOptions.DontRequireReceiver);
            enemies[i].SendMessage("ResetEnemyToStartPosition", SendMessageOptions.DontRequireReceiver);
            enemies[i].SendMessage("ResetEnemy", SendMessageOptions.DontRequireReceiver);
        }
    }

    private void ShowMessage(string message)
    {
        if (hudController != null)
        {
            hudController.ShowSystemMessage(message, 2f);
        }
    }
}
