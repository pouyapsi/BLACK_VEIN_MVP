using UnityEngine;

public class ChapterEndTrigger : MonoBehaviour
{
    [Header("References")]
    public ObjectiveManager objectiveManager;

    [Header("Requirement")]
    public string requiredKeyItemId = "DowntownGateKeycard";
    public bool requireKeyItem = true;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
        {
            return;
        }

        PlayerInventoryController inventory = other.GetComponentInParent<PlayerInventoryController>();

        if (inventory == null)
        {
            return;
        }

        if (requireKeyItem && !inventory.HasKeyItem(requiredKeyItemId))
        {
            Debug.Log("Chapter end trigger blocked. Missing key item: " + requiredKeyItemId);
            return;
        }

        triggered = true;

        if (objectiveManager != null)
        {
            objectiveManager.OnChapterEndReached();
        }

        Debug.Log("Player reached Chapter End Trigger.");
    }
}