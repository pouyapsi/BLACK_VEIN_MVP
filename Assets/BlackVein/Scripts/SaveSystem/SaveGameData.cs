using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveGameData
{
    [Header("Save Info")]
    public string saveId;
    public string displayName;
    public string sceneName;
    public string savedAtUtc;
    public string lastObjective;

    [Header("Player State")]
    public int playerHealth;
    public int currentAmmo;
    public int reserveAmmo;

    [Header("Legacy Healing")]
    public int firstAidCount;

    [Header("Healing Items")]
    public int bandageCount;
    public int firstAidKitCount;
    public int medKitCount;

    [Header("Crafting Materials")]
    public int herbCount;
    public int clothCount;
    public int alcoholCount;

    [Header("World Pickups")]
    public List<string> collectedPickupIds = new List<string>();

    [Header("Player Transform")]
    public float playerPositionX;
    public float playerPositionY;
    public float playerPositionZ;
    public float playerRotationY;

    public Vector3 GetPlayerPosition()
    {
        return new Vector3(playerPositionX, playerPositionY, playerPositionZ);
    }

    public void SetPlayerPosition(Vector3 position)
    {
        playerPositionX = position.x;
        playerPositionY = position.y;
        playerPositionZ = position.z;
    }

    public void SetPlayerRotationY(float rotationY)
    {
        playerRotationY = rotationY;
    }
}
