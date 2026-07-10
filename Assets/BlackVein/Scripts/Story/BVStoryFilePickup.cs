using UnityEngine;

public class BVStoryFilePickup : MonoBehaviour
{
    [Header("Story File")]
    public BVStoryFileData fileData;

    [Header("Prompt")]
    public string interactionPrompt = "Press E / A to read file";

    [Header("References")]
    public PlayerHUDController hudController;
    public BVStoryJournalController journalController;
    public SavablePickupItem savablePickup;

    [Header("Behaviour")]
    public bool disableAfterPickup = true;
    public bool showFullFileOnPickup = true;

    private bool playerInRange;
    private bool pickedUp;

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }

        if (journalController == null)
        {
            journalController = FindFirstObjectByType<BVStoryJournalController>();
        }

        if (savablePickup == null)
        {
            savablePickup = GetComponent<SavablePickupItem>();
        }
    }

    private void Update()
    {
        if (!playerInRange || pickedUp) return;

        if (BVInteractInput.ReadInteractPressed())
        {
            PickUpFile();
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

    public void PickUpFile()
    {
        pickedUp = true;

        BVHudUtility.HidePrompt(hudController);

        if (journalController != null)
        {
            journalController.AddFile(fileData);
        }

        if (fileData != null && showFullFileOnPickup)
        {
            string text = fileData.title + "\n" + fileData.body;
            BVHudUtility.ShowSystemMessage(hudController, text, 5f);
        }
        else
        {
            BVHudUtility.ShowSystemMessage(hudController, "File added.", 2f);
        }

        if (savablePickup != null)
        {
            savablePickup.MarkCollected();
        }

        if (disableAfterPickup)
        {
            gameObject.SetActive(false);
        }
    }
}
