using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveStorageService
{
    private const string SaveFolderName = "BlackVeinSaves";
    private const string SaveIndexFileName = "save_index.json";

    private string SaveFolderPath
    {
        get
        {
            return Path.Combine(Application.persistentDataPath, SaveFolderName);
        }
    }

    private string SaveIndexPath
    {
        get
        {
            return Path.Combine(SaveFolderPath, SaveIndexFileName);
        }
    }

    public SaveIndexData LoadIndex()
    {
        EnsureSaveFolderExists();

        if (!File.Exists(SaveIndexPath))
        {
            return new SaveIndexData();
        }

        try
        {
            string json = File.ReadAllText(SaveIndexPath);
            SaveIndexData indexData = JsonUtility.FromJson<SaveIndexData>(json);

            if (indexData == null)
            {
                return new SaveIndexData();
            }

            if (indexData.slots == null)
            {
                indexData.slots = new List<SaveSlotSummary>();
            }

            return indexData;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("SaveStorageService: Could not load save index. " + exception.Message);
            return new SaveIndexData();
        }
    }

    public void SaveIndex(SaveIndexData indexData)
    {
        EnsureSaveFolderExists();

        if (indexData == null)
        {
            indexData = new SaveIndexData();
        }

        if (indexData.slots == null)
        {
            indexData.slots = new List<SaveSlotSummary>();
        }

        try
        {
            string json = JsonUtility.ToJson(indexData, true);
            File.WriteAllText(SaveIndexPath, json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("SaveStorageService: Could not save index. " + exception.Message);
        }
    }

    public List<SaveSlotSummary> GetSaveSlots()
    {
        SaveIndexData indexData = LoadIndex();

        if (indexData.slots == null)
        {
            indexData.slots = new List<SaveSlotSummary>();
        }

        return indexData.slots;
    }

    public SaveGameData LoadSlot(string saveId)
    {
        if (string.IsNullOrWhiteSpace(saveId))
        {
            Debug.LogWarning("SaveStorageService: saveId is empty.");
            return null;
        }

        string savePath = GetSaveSlotPath(saveId);

        if (!File.Exists(savePath))
        {
            Debug.LogWarning("SaveStorageService: Save file not found: " + saveId);
            return null;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            return JsonUtility.FromJson<SaveGameData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("SaveStorageService: Could not load save slot. " + exception.Message);
            return null;
        }
    }

    public string SaveNewSlot(SaveGameData data)
    {
        EnsureSaveFolderExists();

        if (data == null)
        {
            Debug.LogWarning("SaveStorageService: Save data is null.");
            return "";
        }

        SaveIndexData indexData = LoadIndex();

        string newSaveId = CreateNewSaveId();
        data.saveId = newSaveId;

        if (string.IsNullOrWhiteSpace(data.displayName))
        {
            data.displayName = "Save " + (indexData.slots.Count + 1);
        }

        WriteSaveFile(data);

        SaveSlotSummary summary = SaveSlotSummary.FromSaveGameData(data);
        indexData.slots.Add(summary);
        indexData.lastUsedSaveId = newSaveId;

        SaveIndex(indexData);

        Debug.Log("SaveStorageService: New save created: " + newSaveId);

        return newSaveId;
    }

    public void OverwriteSlot(string saveId, SaveGameData data)
    {
        EnsureSaveFolderExists();

        if (string.IsNullOrWhiteSpace(saveId))
        {
            Debug.LogWarning("SaveStorageService: Cannot overwrite empty saveId.");
            return;
        }

        if (data == null)
        {
            Debug.LogWarning("SaveStorageService: Save data is null.");
            return;
        }

        SaveIndexData indexData = LoadIndex();

        data.saveId = saveId;

        WriteSaveFile(data);

        SaveSlotSummary updatedSummary = SaveSlotSummary.FromSaveGameData(data);

        bool found = false;

        for (int i = 0; i < indexData.slots.Count; i++)
        {
            if (indexData.slots[i].saveId == saveId)
            {
                indexData.slots[i] = updatedSummary;
                found = true;
                break;
            }
        }

        if (!found)
        {
            indexData.slots.Add(updatedSummary);
        }

        indexData.lastUsedSaveId = saveId;

        SaveIndex(indexData);

        Debug.Log("SaveStorageService: Save overwritten: " + saveId);
    }

    public string QuickSave(SaveGameData data)
    {
        SaveIndexData indexData = LoadIndex();

        if (string.IsNullOrWhiteSpace(indexData.lastUsedSaveId))
        {
            return SaveNewSlot(data);
        }

        string savePath = GetSaveSlotPath(indexData.lastUsedSaveId);

        if (!File.Exists(savePath))
        {
            return SaveNewSlot(data);
        }

        OverwriteSlot(indexData.lastUsedSaveId, data);

        return indexData.lastUsedSaveId;
    }

    public bool HasAnySave()
    {
        SaveIndexData indexData = LoadIndex();
        return indexData.slots != null && indexData.slots.Count > 0;
    }

    public string CreateNewSaveId()
    {
        return DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff");
    }

    private void WriteSaveFile(SaveGameData data)
    {
        EnsureSaveFolderExists();

        string savePath = GetSaveSlotPath(data.saveId);
        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);
    }

    private string GetSaveSlotPath(string saveId)
    {
        return Path.Combine(SaveFolderPath, "save_" + saveId + ".json");
    }

    private void EnsureSaveFolderExists()
    {
        if (!Directory.Exists(SaveFolderPath))
        {
            Directory.CreateDirectory(SaveFolderPath);
        }
    }
}