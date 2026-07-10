using UnityEngine;
using UnityEngine.Events;

public class BVInspectableObject : MonoBehaviour
{
    [Header("Inspect Text")]
    [TextArea(2, 6)] public string inspectMessage = "Nothing useful.";
    public float messageDuration = 3f;

    [Header("Prompt")]
    public string interactionPrompt = "Press E / A to inspect";

    [Header("References")]
    public PlayerHUDController hudController;
    public SavablePickupItem savablePickup;

    [Header("Behaviour")]
    public bool oneTime = false;
    public bool disableAfterInspect = false;

    [Header("Events")]
    public UnityEvent onInspected;

    private bool playerInRange;
    private bool inspected;

    private void Awake()
    {
        if (savablePickup == null)
        {
            savablePickup = GetComponent<SavablePickupItem>();
        }

        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }
    }

    private void Update()
    {
        if (!playerInRange) return;
        if (oneTime && inspected) return;

        if (BVInteractInput.ReadInteractPressed())
        {
            Inspect();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        playerInRange = true;
        BVHudUtility.ShowPrompt(hudController, interactionPrompt);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        playerInRange = false;
        BVHudUtility.HidePrompt(hudController);
    }

    public void Inspect()
    {
        inspected = true;

        BVHudUtility.HidePrompt(hudController);
        BVHudUtility.ShowSystemMessage(hudController, inspectMessage, messageDuration);

        if (savablePickup != null)
        {
            savablePickup.MarkCollected();
        }

        onInspected.Invoke();

        if (disableAfterInspect)
        {
            gameObject.SetActive(false);
        }
    }
}
