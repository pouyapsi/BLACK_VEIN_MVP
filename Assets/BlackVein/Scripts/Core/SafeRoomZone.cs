using UnityEngine;

public class SafeRoomZone : MonoBehaviour
{
    [Header("References")]
    public PlayerHUDController hudController;

    [Header("Messages")]
    public string enterMessage = "SAFE ROOM";
    public string exitMessage = "";
    public string enemyBlockedMessage = "ENEMY CANNOT ENTER SAFE ROOM";

    [Header("Enemy Rules")]
    public bool resetEnemiesWhenPlayerEnters = true;
    public bool resetEnemyIfEnemyEnters = true;

    private void OnTriggerEnter(Collider other)
    {
        PlayerSafeRoomState safeRoomState = other.GetComponentInParent<PlayerSafeRoomState>();

        if (safeRoomState != null)
        {
            safeRoomState.EnterSafeRoom();

            if (resetEnemiesWhenPlayerEnters)
            {
                ResetAllEnemies();
            }

            if (hudController != null)
            {
                hudController.ShowSystemMessage(enterMessage, 2.5f);
            }

            Debug.Log("Safe Room activated for player.");
            return;
        }

        BasicInfectedAI enemy = other.GetComponentInParent<BasicInfectedAI>();

        if (enemy != null && resetEnemyIfEnemyEnters)
        {
            enemy.ResetEnemyState();

            if (hudController != null)
            {
                hudController.ShowSystemMessage(enemyBlockedMessage, 1.5f);
            }

            Debug.Log(enemy.gameObject.name + " was blocked by Safe Room.");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        BasicInfectedAI enemy = other.GetComponentInParent<BasicInfectedAI>();

        if (enemy != null && resetEnemyIfEnemyEnters)
        {
            enemy.ResetEnemyState();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerSafeRoomState safeRoomState = other.GetComponentInParent<PlayerSafeRoomState>();

        if (safeRoomState == null)
        {
            return;
        }

        safeRoomState.ExitSafeRoom();

        if (hudController != null && !string.IsNullOrWhiteSpace(exitMessage))
        {
            hudController.ShowSystemMessage(exitMessage, 2f);
        }
    }

    private void ResetAllEnemies()
    {
        BasicInfectedAI[] enemies = FindObjectsByType<BasicInfectedAI>(FindObjectsSortMode.None);

        foreach (BasicInfectedAI enemy in enemies)
        {
            enemy.ResetEnemyState();
        }

        Debug.Log("All enemies reset because player entered Safe Room.");
    }
}