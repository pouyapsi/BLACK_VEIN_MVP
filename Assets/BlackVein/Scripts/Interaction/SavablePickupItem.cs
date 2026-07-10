using UnityEngine;

public class SavablePickupItem : MonoBehaviour
{
    [Header("Save Identity")]
    public string pickupId = "";

    [Header("Runtime State")]
    public bool isCollected;

    [Header("Restore")]
    public bool restoreActiveStateWhenNotCollected = true;

    private bool activeAtSceneStart;

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(pickupId))
        {
            pickupId = gameObject.name;
        }

        activeAtSceneStart = gameObject.activeSelf;
    }

    public void MarkCollected()
    {
        isCollected = true;
    }

    public void ApplyCollectedState(bool collected)
    {
        isCollected = collected;

        if (collected)
        {
            gameObject.SetActive(false);
            return;
        }

        if (restoreActiveStateWhenNotCollected)
        {
            gameObject.SetActive(activeAtSceneStart);
        }
    }
}
