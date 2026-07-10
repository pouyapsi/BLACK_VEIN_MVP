using UnityEngine;

public class BVObjectiveTrigger : MonoBehaviour
{
    [Header("Objective")]
    [TextArea(1, 3)] public string objectiveText = "New objective.";
    public bool advanceObjectiveChain;
    public int setObjectiveIndex = -1;

    [Header("References")]
    public PlayerHUDController hudController;
    public BVObjectiveChainController objectiveChain;
    public SavablePickupItem savablePickup;

    [Header("Behaviour")]
    public bool triggerOnce = true;
    public bool disableAfterTrigger = true;

    private bool triggered;

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }

        if (objectiveChain == null)
        {
            objectiveChain = FindFirstObjectByType<BVObjectiveChainController>();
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

        if (objectiveChain != null)
        {
            if (setObjectiveIndex >= 0)
            {
                objectiveChain.SetObjectiveIndex(setObjectiveIndex);
            }
            else if (advanceObjectiveChain)
            {
                objectiveChain.AdvanceObjective();
            }
            else
            {
                BVHudUtility.SetObjectiveText(hudController, objectiveText, 3f);
            }
        }
        else
        {
            BVHudUtility.SetObjectiveText(hudController, objectiveText, 3f);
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
