using System.Collections.Generic;
using UnityEngine;

public class PlayerInventoryController : MonoBehaviour
{
    [Header("Debug Inventory")]
    public List<string> keyItems = new List<string>();

    public void AddKeyItem(string keyItemId)
    {
        if (string.IsNullOrWhiteSpace(keyItemId))
        {
            return;
        }

        if (keyItems.Contains(keyItemId))
        {
            Debug.Log("Inventory already has key item: " + keyItemId);
            return;
        }

        keyItems.Add(keyItemId);
        Debug.Log("Key item added: " + keyItemId);
    }

    public bool HasKeyItem(string keyItemId)
    {
        return keyItems.Contains(keyItemId);
    }
}