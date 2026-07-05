using UnityEngine;

public class SafeRoomMenuController : MonoBehaviour
{
    [Header("Legacy Controller")]
    public bool disabledForNow = true;

    private void Awake()
    {
        Debug.Log("SafeRoomMenuController is disabled for now. Save console uses SafeRoomSaveMenuController.");
    }
}