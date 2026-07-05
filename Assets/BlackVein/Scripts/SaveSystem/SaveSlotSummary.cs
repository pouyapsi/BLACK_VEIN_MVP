using System;

[Serializable]
public class SaveSlotSummary
{
    public string saveId;
    public string displayName;
    public string sceneName;
    public string savedAtUtc;
    public string lastObjective;

    public static SaveSlotSummary FromSaveGameData(SaveGameData data)
    {
        SaveSlotSummary summary = new SaveSlotSummary();

        if (data == null)
        {
            return summary;
        }

        summary.saveId = data.saveId;
        summary.displayName = data.displayName;
        summary.sceneName = data.sceneName;
        summary.savedAtUtc = data.savedAtUtc;
        summary.lastObjective = data.lastObjective;

        return summary;
    }
}