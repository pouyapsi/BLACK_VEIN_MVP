using System;
using System.Collections.Generic;

[Serializable]
public class SaveIndexData
{
    public string lastUsedSaveId = "";
    public List<SaveSlotSummary> slots = new List<SaveSlotSummary>();
}