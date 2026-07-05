using UnityEngine;

public class DamageableTarget : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    private void Awake()
    {
        ResetHealth();
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        Debug.Log(gameObject.name + " took damage: " + damageAmount + ". HP left = " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " destroyed.");
        Destroy(gameObject);
    }
}