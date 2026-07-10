using UnityEngine;

public class BVSafeRoomRestInteraction : MonoBehaviour
{
    [Header("References")]
    public PlayerHUDController hudController;
    public SaveGameManager saveGameManager;

    [Header("Prompt")]
    public string interactionPrompt = "Press E / A to rest";

    [Header("Messages")]
    public string restedMessage = "Shiva recovered.";
    public string notSafeMessage = "Find a safe room first.";

    [Header("Behaviour")]
    public bool requireSafeRoomState = true;
    public bool quickSaveAfterRest = false;

    private PlayerHealthController playerHealth;
    private PlayerSafeRoomState playerSafeRoomState;
    private bool playerInRange;

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }

        if (saveGameManager == null)
        {
            saveGameManager = FindFirstObjectByType<SaveGameManager>();
        }
    }

    private void Update()
    {
        if (!playerInRange) return;

        if (BVInteractInput.ReadInteractPressed())
        {
            Rest();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealthController health = other.GetComponentInParent<PlayerHealthController>();

        if (health == null) return;

        playerHealth = health;
        playerSafeRoomState = other.GetComponentInParent<PlayerSafeRoomState>();
        playerInRange = true;

        BVHudUtility.ShowPrompt(hudController, interactionPrompt);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        playerHealth = null;
        playerSafeRoomState = null;
        playerInRange = false;

        BVHudUtility.HidePrompt(hudController);
    }

    public void Rest()
    {
        if (playerHealth == null) return;

        if (requireSafeRoomState && (playerSafeRoomState == null || !playerSafeRoomState.IsInSafeRoom))
        {
            BVHudUtility.ShowSystemMessage(hudController, notSafeMessage, 2f);
            return;
        }

        playerHealth.currentHealth = playerHealth.maxHealth;

        BVHudUtility.HidePrompt(hudController);
        BVHudUtility.ShowSystemMessage(hudController, restedMessage, 2f);

        if (quickSaveAfterRest && saveGameManager != null)
        {
            saveGameManager.QuickSave();
        }
    }
}
