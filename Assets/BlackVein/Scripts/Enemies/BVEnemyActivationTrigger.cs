using UnityEngine;

public class BVEnemyActivationTrigger : MonoBehaviour
{
    [Header("Enemies / Groups To Activate")]
    public GameObject[] objectsToActivate;
    public GameObject[] objectsToDeactivate;

    [Header("Messages")]
    public PlayerHUDController hudController;
    public string triggerMessage = "";

    [Header("Save")]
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

        SetObjectsActive(objectsToActivate, true);
        SetObjectsActive(objectsToDeactivate, false);

        if (!string.IsNullOrWhiteSpace(triggerMessage))
        {
            BVHudUtility.ShowSystemMessage(hudController, triggerMessage, 2f);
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

    private void SetObjectsActive(GameObject[] targets, bool active)
    {
        if (targets == null) return;

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
            {
                targets[i].SetActive(active);
            }
        }
    }
}
