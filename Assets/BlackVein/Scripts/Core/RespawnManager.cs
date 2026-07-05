using UnityEngine;
using UnityEngine.InputSystem;

public class RespawnManager : MonoBehaviour
{
    [Header("Player References")]
    public Transform playerTransform;
    public CharacterController playerController;
    public PlayerHealthController playerHealth;

    [Header("Checkpoint")]
    public Transform currentSavePoint;

    private void Update()
    {
        if (playerHealth == null)
        {
            return;
        }

        if (!playerHealth.IsDead)
        {
            return;
        }

        if (ReadRespawnPressed())
        {
            LoadFromCurrentSavePoint();
        }
    }

    public void SetCurrentSavePoint(Transform newSavePoint)
    {
        if (newSavePoint == null)
        {
            Debug.LogWarning("RespawnManager: New save point is null.");
            return;
        }

        currentSavePoint = newSavePoint;

        Debug.Log("Last save point updated to: " + newSavePoint.name);
    }

    public void LoadFromCurrentSavePoint()
    {
        if (playerTransform == null || currentSavePoint == null || playerHealth == null)
        {
            Debug.LogWarning("RespawnManager: Missing player or save point reference.");
            return;
        }

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        playerTransform.position = currentSavePoint.position;
        playerTransform.rotation = currentSavePoint.rotation;

        if (playerController != null)
        {
            playerController.enabled = true;
        }

        playerHealth.ReviveFull();

        ResetEnemies();

        Debug.Log("Loaded from last save point.");
    }

    private void ResetEnemies()
    {
        BasicInfectedAI[] enemies = FindObjectsByType<BasicInfectedAI>(FindObjectsSortMode.None);

        foreach (BasicInfectedAI enemy in enemies)
        {
            enemy.ResetEnemyState();
        }
    }

    private bool ReadRespawnPressed()
    {
        bool pressed = false;

        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.rKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            pressed = pressed || gamepad.buttonSouth.wasPressedThisFrame;
        }

        return pressed;
    }

    private Gamepad GetActiveGamepad()
    {
        if (Gamepad.current != null)
        {
            return Gamepad.current;
        }

        if (Gamepad.all.Count > 0)
        {
            return Gamepad.all[0];
        }

        return null;
    }
}