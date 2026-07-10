using UnityEngine;
using UnityEngine.Events;

public class BVPuzzleSwitch : MonoBehaviour
{
    [Header("State")]
    public bool isActivated;

    [Header("Prompt")]
    public string interactionPrompt = "Press E / A to activate";
    public string activatedMessage = "Switch activated.";

    [Header("References")]
    public PlayerHUDController hudController;
    public BVPuzzleGateController linkedGate;
    public SavablePickupItem savablePickup;

    [Header("Behaviour")]
    public bool oneTime = true;

    [Header("Events")]
    public UnityEvent onActivated;

    private bool playerInRange;

    public bool IsActivated
    {
        get { return isActivated; }
    }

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

    private void Update()
    {
        if (!playerInRange) return;

        if (BVInteractInput.ReadInteractPressed())
        {
            ActivateSwitch();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        playerInRange = true;

        if (!isActivated || !oneTime)
        {
            BVHudUtility.ShowPrompt(hudController, interactionPrompt);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        playerInRange = false;
        BVHudUtility.HidePrompt(hudController);
    }

    public void ActivateSwitch()
    {
        if (oneTime && isActivated) return;

        isActivated = true;

        if (savablePickup != null)
        {
            savablePickup.MarkCollected();
        }

        BVHudUtility.HidePrompt(hudController);
        BVHudUtility.ShowSystemMessage(hudController, activatedMessage, 2f);

        onActivated.Invoke();

        if (linkedGate != null)
        {
            linkedGate.RefreshGateState();
        }
    }
}
