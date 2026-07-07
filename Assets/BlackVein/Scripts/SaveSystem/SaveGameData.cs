using System;
using UnityEngine;

[Serializable]
public class SaveGameData
{
    public string saveId;
    public string displayName;
    public string sceneName;
    public string savedAtUtc;
    public string lastObjective;

    public int playerHealth;
    public int currentAmmo;
    public int reserveAmmo;
    public int firstAidCount;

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