using UnityEngine;

public class PlayerSafeRoomState : MonoBehaviour
{
    public bool IsInSafeRoom { get; private set; }

    public void EnterSafeRoom()
    {
        IsInSafeRoom = true;
        Debug.Log("Shiva entered Safe Room.");
    }

    public void ExitSafeRoom()
    {
        IsInSafeRoom = false;
        Debug.Log("Shiva exited Safe Room.");
    }
}