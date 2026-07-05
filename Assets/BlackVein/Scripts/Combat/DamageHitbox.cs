using UnityEngine;

public class DamageHitbox : MonoBehaviour
{
    [Header("Target")]
    public DamageableTarget target;

    [Header("Hit Zone")]
    public string hitZoneName = "Body";
    public float damageMultiplier = 1f;

    private void Awake()
    {
        if (target == null)
        {
            target = GetComponentInParent<DamageableTarget>();
        }
    }

    public void ApplyDamage(int baseDamage)
    {
        if (target == null)
        {
            Debug.LogWarning(gameObject.name + " has no DamageableTarget assigned.");
            return;
        }

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * damageMultiplier));

        Debug.Log(
            "Hit Zone: " + hitZoneName +
            " | Base Damage: " + baseDamage +
            " | Final Damage: " + finalDamage
        );

        target.TakeDamage(finalDamage);
    }
}