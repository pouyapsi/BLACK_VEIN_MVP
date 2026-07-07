using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveGameManager : MonoBehaviour
{
    [Header("Player References")]
    public Transform playerTransform;
    public CharacterController playerController;
    public PlayerHealthController playerHealth;
    public PlayerWeaponController playerWeapon;
    public PlayerHealingItemController playerHealing;

    [Header("HUD / Objective")]
    public PlayerHUDController hudController;
    public string fallbackObjectiveText = "Find the Downtown Gate Keycard";

    private SaveStorageService storageService;

    private void Awake()
    {
        storageService = new SaveStorageService();
    }

    public string QuickSave()
    {
        SaveGameData data = BuildSaveData("", "");

        string saveId = storageService.QuickSave(data);

        if (hudController != null)
        {
            hudController.ShowSystemMessage("Quick saved.", 2f);
        }

        Debug.Log("Quick Save completed. SaveId = " + saveId);

        return saveId;
    }

    public string SaveNew()
    {
        List<SaveSlotSummary> slots = storageService.GetSaveSlots();

        string displayName = "Save " + (slots.Count + 1);
        SaveGameData data = BuildSaveData("", displayName);

        string saveId = storageService.SaveNewSlot(data);

        if (hudController != null)
        {
            hudController.ShowSystemMessage("Saved.", 2f);
        }

        Debug.Log("New Save completed. SaveId = " + saveId);

        return saveId;
    }

    public void OverwriteSave(string saveId)
    {
        if (string.IsNullOrWhiteSpace(saveId))
        {
            Debug.LogWarning("SaveGameManager: Cannot overwrite empty saveId.");
            return;
        }

        SaveGameData existingData = storageService.LoadSlot(saveId);

        string displayName = "Save";

        if (existingData != null && !string.IsNullOrWhiteSpace(existingData.displayName))
        {
            displayName = existingData.displayName;
        }

        SaveGameData data = BuildSaveData(saveId, displayName);

        storageService.OverwriteSlot(saveId, data);

        if (playerHealing != null)
        {
            data.firstAidCount = playerHealing.firstAidCount;
        }

        if (hudController != null)
        {
            hudController.ShowSystemMessage("Save updated.", 2f);
        }

        Debug.Log("Overwrite Save completed. SaveId = " + saveId);
    }

    public void LoadSave(string saveId)
    {
        SaveGameData data = storageService.LoadSlot(saveId);

        if (data == null)
        {
            if (hudController != null)
            {
                hudController.ShowSystemMessage("Couldn't load that save.", 2f);
            }

            return;
        }

        ApplySaveData(data);

        if (hudController != null)
        {
            hudController.ShowSystemMessage("Loaded.", 2f);
        }

        Debug.Log("Load completed. SaveId = " + saveId);
    }

    public void LoadLastUsedSave()
    {
        SaveIndexData indexData = storageService.LoadIndex();

        if (indexData == null || string.IsNullOrWhiteSpace(indexData.lastUsedSaveId))
        {
            if (hudController != null)
            {
                hudController.ShowSystemMessage("No save found.", 2f);
            }

            return;
        }

        LoadSave(indexData.lastUsedSaveId);
    }

    public List<SaveSlotSummary> GetSaveSlots()
    {
        return storageService.GetSaveSlots();
    }

    public bool HasAnySave()
    {
        return storageService.HasAnySave();
    }

    private SaveGameData BuildSaveData(string saveId, string displayName)
    {
        SaveGameData data = new SaveGameData();

        data.saveId = saveId;
        data.displayName = displayName;
        data.sceneName = SceneManager.GetActiveScene().name;
        data.savedAtUtc = DateTime.UtcNow.ToString("o");
        data.lastObjective = GetCurrentObjectiveText();

        if (playerHealth != null)
        {
            data.playerHealth = playerHealth.currentHealth;
        }
        else
        {
            data.playerHealth = 100;
        }

        if (playerWeapon != null)
        {
            data.currentAmmo = playerWeapon.currentAmmo;
            data.reserveAmmo = playerWeapon.reserveAmmo;
        }
        else
        {
            data.currentAmmo = 12;
            data.reserveAmmo = 24;
        }

        if (playerTransform != null)
        {
            data.SetPlayerPosition(playerTransform.position);
            data.SetPlayerRotationY(playerTransform.eulerAngles.y);
        }

        return data;
    }

    private void ApplySaveData(SaveGameData data)
    {
        if (data == null)
        {
            return;
        }

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        if (playerTransform != null)
        {
            playerTransform.position = data.GetPlayerPosition();
            playerTransform.rotation = Quaternion.Euler(0f, data.playerRotationY, 0f);
        }

        if (playerController != null)
        {
            playerController.enabled = true;
        }

        if (playerHealth != null)
        {
            playerHealth.ReviveFull();
            playerHealth.currentHealth = Mathf.Clamp(data.playerHealth, 1, playerHealth.maxHealth);
        }
        if (playerHealing != null)
        {
            playerHealing.firstAidCount = Mathf.Clamp(
                data.firstAidCount,
                0,
                playerHealing.maxFirstAidCount
            );
        }

        if (playerWeapon != null)
        {
            playerWeapon.currentAmmo = Mathf.Max(0, data.currentAmmo);
            playerWeapon.reserveAmmo = Mathf.Max(0, data.reserveAmmo);
        }

        ResetEnemies();
    }

    private string GetCurrentObjectiveText()
    {
        if (hudController != null && hudController.objectiveText != null)
        {
            string text = hudController.objectiveText.text;

            if (!string.IsNullOrWhiteSpace(text))
            {
                return text;
            }
        }

        return fallbackObjectiveText;
    }

    private void ResetEnemies()
    {
        BasicInfectedAI[] enemies = FindObjectsByType<BasicInfectedAI>(FindObjectsSortMode.None);

        foreach (BasicInfectedAI enemy in enemies)
        {
            enemy.ResetEnemyState();
        }
    }
}