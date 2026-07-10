using UnityEngine;

public class BVCheckpointQuickSaveTrigger : MonoBehaviour
{
    [Header("References")]
    public SaveGameManager saveGameManager;
    public PlayerHUDController hudController;
    public SavablePickupItem savablePickup;

    [Header("Messages")]
    public string checkpointMessage = "Checkpoint reached.";

    [Header("Behaviour")]
    public bool quickSaveOnTrigger = true;
    public bool triggerOnce = true;
    public bool disableAfterTrigger = true;

    private bool triggered;

    private void Awake()
    {
        if (saveGameManager == null)
        {
            saveGameManager = FindFirstObjectByType<SaveGameManager>();
        }

        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }

        if (savablePickup == null)
        {
            savablePickup = GetComponent<SavablePickupItem>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered && triggerOnce) return;
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        triggered = true;

        BVHudUtility.ShowSystemMessage(hudController, checkpointMessage, 2f);

        if (quickSaveOnTrigger && saveGameManager != null)
        {
            saveGameManager.QuickSave();
        }

        if (savablePickup != null)
        {
            savablePickup.MarkCollected();
        }

        if (disableAfterTrigger)
        {
            gameObject.SetActive(false);
        }
    }
}
