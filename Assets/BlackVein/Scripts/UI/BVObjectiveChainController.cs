using UnityEngine;

public class BVObjectiveChainController : MonoBehaviour
{
    [Header("References")]
    public PlayerHUDController hudController;

    [Header("Objectives")]
    [TextArea(1, 3)] public string[] objectives;
    public int currentObjectiveIndex;

    [Header("Messages")]
    public float objectiveMessageDuration = 3f;

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }
    }

    private void Start()
    {
        ShowCurrentObjective();
    }

    public void ShowCurrentObjective()
    {
        string objective = GetCurrentObjectiveText();

        if (!string.IsNullOrWhiteSpace(objective))
        {
            BVHudUtility.SetObjectiveText(hudController, objective, objectiveMessageDuration);
        }
    }

    public void SetObjectiveIndex(int index)
    {
        if (objectives == null || objectives.Length == 0)
        {
            currentObjectiveIndex = 0;
            return;
        }

        currentObjectiveIndex = Mathf.Clamp(index, 0, objectives.Length - 1);
        ShowCurrentObjective();
    }

    public void AdvanceObjective()
    {
        SetObjectiveIndex(currentObjectiveIndex + 1);
    }

    public string GetCurrentObjectiveText()
    {
        if (objectives == null || objectives.Length == 0) return "";

        int safeIndex = Mathf.Clamp(currentObjectiveIndex, 0, objectives.Length - 1);
        return objectives[safeIndex];
    }
}
