using UnityEngine;

public class VaultObstacle : MonoBehaviour
{
    [Header("Landing Points")]
    public Transform landingPointA;
    public Transform landingPointB;

    [Header("Vault Settings")]
    public float vaultHeight = 0.65f;
    public float vaultDuration = 0.5f;

    [Header("Rules")]
    public bool shivaCanVault = true;
    public bool basicInfectedCanVault = false;
    public bool advancedInfectedCanVault = true;

    public Vector3 GetLandingPosition(Vector3 actorPosition)
    {
        if (landingPointA != null && landingPointB != null)
        {
            float distanceToA = Vector3.Distance(actorPosition, landingPointA.position);
            float distanceToB = Vector3.Distance(actorPosition, landingPointB.position);

            if (distanceToA <= distanceToB)
            {
                return landingPointB.position;
            }

            return landingPointA.position;
        }

        Vector3 fallbackPosition = transform.position + transform.forward * 2f;
        return fallbackPosition;
    }
}