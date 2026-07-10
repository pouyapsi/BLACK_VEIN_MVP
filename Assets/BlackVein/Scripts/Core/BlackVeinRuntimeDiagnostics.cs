using UnityEngine;

public class BlackVeinRuntimeDiagnostics : MonoBehaviour
{
    [Header("Check Options")]
    public bool runOnStart = true;
    public bool logSuccess = true;

    private void Start()
    {
        if (runOnStart)
        {
            RunChecks();
        }
    }

    [ContextMenu("Run BLACK VEIN Runtime Checks")]
    public void RunChecks()
    {
        CheckObject("PLAYER_Shiva");
        CheckObject("HUD_Canvas");
        CheckObject("GM_SaveGameManager");

        GameObject player = GameObject.Find("PLAYER_Shiva");

        if (player != null)
        {
            CheckComponent<CharacterController>(player, "PLAYER_Shiva needs CharacterController.");
            CheckComponent<PlayerHealthController>(player, "PLAYER_Shiva needs PlayerHealthController.");
            CheckComponent<PlayerHealingItemController>(player, "PLAYER_Shiva needs PlayerHealingItemController.");
        }

        GameObject hud = GameObject.Find("HUD_Canvas");

        if (hud != null)
        {
            CheckComponent<PlayerHUDController>(hud, "HUD_Canvas needs PlayerHUDController.");
        }

        if (logSuccess)
        {
            Debug.Log("BLACK VEIN runtime diagnostics finished.");
        }
    }

    private void CheckObject(string objectName)
    {
        if (GameObject.Find(objectName) == null)
        {
            Debug.LogWarning("Missing object: " + objectName);
        }
    }

    private void CheckComponent<T>(GameObject target, string warning) where T : Component
    {
        if (target.GetComponent<T>() == null)
        {
            Debug.LogWarning(warning);
        }
    }
}
