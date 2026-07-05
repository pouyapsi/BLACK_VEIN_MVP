using System.Collections;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    [Header("Damage Visual Feedback")]
    public MeshRenderer bodyRenderer;
    public Color normalColor = Color.white;
    public Color damageColor = Color.red;
    public float damageFlashDuration = 0.15f;

    public bool IsDead => isDead;

    private bool isDead;
    private Coroutine damageFlashRoutine;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (bodyRenderer == null)
        {
            bodyRenderer = GetComponent<MeshRenderer>();
        }

        if (bodyRenderer != null)
        {
            normalColor = bodyRenderer.material.color;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damageAmount;

        Debug.Log("Shiva took damage: " + damageAmount + ". HP left = " + currentHealth);

        PlayDamageFlash();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ReviveFull()
    {
        isDead = false;
        currentHealth = maxHealth;

        if (damageFlashRoutine != null)
        {
            StopCoroutine(damageFlashRoutine);
            damageFlashRoutine = null;
        }

        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = normalColor;
        }

        Debug.Log("Shiva revived. HP restored.");
    }

    private void PlayDamageFlash()
    {
        if (bodyRenderer == null)
        {
            return;
        }

        if (damageFlashRoutine != null)
        {
            StopCoroutine(damageFlashRoutine);
        }

        damageFlashRoutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        bodyRenderer.material.color = damageColor;

        yield return new WaitForSeconds(damageFlashDuration);

        if (!isDead && bodyRenderer != null)
        {
            bodyRenderer.material.color = normalColor;
        }
    }

    private void Die()
    {
        isDead = true;
        currentHealth = 0;

        Debug.Log("Shiva is dead.");

        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = Color.black;
        }
    }
}