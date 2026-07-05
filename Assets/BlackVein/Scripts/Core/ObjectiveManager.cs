using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    [Header("References")]
    public PlayerHUDController hudController;

    [Header("Objective Texts")]
    public string startingObjective = "Find the Downtown Gate Keycard";
    public string afterKeycardObjective = "Open the Downtown Gate";
    public string afterDoorObjective = "Reach the next checkpoint";
    public string chapterCompleteObjective = "Return to the Safe Room";

    [Header("System Messages")]
    public string chapterCompleteMessage = "CHAPTER 1 OBJECTIVE COMPLETE";

    private bool keycardAcquired;
    private bool doorOpened;
    private bool chapterCompleted;

    private void Start()
    {
        SetObjective(startingObjective);
    }

    public void OnKeycardAcquired()
    {
        if (keycardAcquired)
        {
            return;
        }

        keycardAcquired = true;
        SetObjective(afterKeycardObjective);
    }

    public void OnDoorOpened()
    {
        if (doorOpened)
        {
            return;
        }

        doorOpened = true;
        SetObjective(afterDoorObjective);
    }

    public void OnChapterEndReached()
    {
        if (chapterCompleted)
        {
            return;
        }

        chapterCompleted = true;

        SetObjective(chapterCompleteObjective);

        if (hudController != null)
        {
            hudController.ShowSystemMessage(chapterCompleteMessage, 4f);
        }

        Debug.Log("Chapter 1 objective complete.");
    }

    public void SetObjective(string objective)
    {
        if (hudController != null)
        {
            hudController.SetObjectiveText(objective);
        }

        Debug.Log("Objective updated: " + objective);
    }
}