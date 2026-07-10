using UnityEngine;

public class GameplayHealingFeedbackController : MonoBehaviour
{
    [Header("References")]
    public PlayerHUDController hudController;

    [Header("Feedback Durations")]
    public float bandageFeedbackDuration = 1.2f;
    public float firstAidFeedbackDuration = 1.5f;
    public float medKitFeedbackDuration = 2.0f;

    [Header("Messages")]
    public string bandageMessage = "Bandaging wound...";
    public string firstAidMessage = "Using first aid...";
    public string medKitMessage = "Full treatment...";

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }
    }

    public void PlayFeedback(SurvivalItemType itemType)
    {
        if (hudController == null)
        {
            return;
        }

        hudController.ShowSystemMessage(GetMessage(itemType), GetDuration(itemType));
    }

    private string GetMessage(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return bandageMessage;
            case SurvivalItemType.FirstAidKit:
                return firstAidMessage;
            case SurvivalItemType.MedKit:
                return medKitMessage;
            default:
                return "Using item...";
        }
    }

    private float GetDuration(SurvivalItemType itemType)
    {
        switch (itemType)
        {
            case SurvivalItemType.Bandage:
                return bandageFeedbackDuration;
            case SurvivalItemType.FirstAidKit:
                return firstAidFeedbackDuration;
            case SurvivalItemType.MedKit:
                return medKitFeedbackDuration;
            default:
                return 1f;
        }
    }
}
