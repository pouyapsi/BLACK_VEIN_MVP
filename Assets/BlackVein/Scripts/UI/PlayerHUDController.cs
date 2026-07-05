using TMPro;
using UnityEngine;

public class PlayerHUDController : MonoBehaviour
{
    [Header("Player References")]
    public PlayerHealthController playerHealth;
    public PlayerWeaponController playerWeapon;

    [Header("HUD Text References")]
    public TMP_Text healthText;
    public TMP_Text ammoText;
    public TMP_Text gameOverText;
    public TMP_Text interactionText;
    public TMP_Text systemMessageText;
    public TMP_Text objectiveText;

    private float systemMessageTimer;

    private void Update()
    {
        UpdateHealthText();
        UpdateAmmoText();
        UpdateGameOverText();
        UpdateSystemMessageTimer();
    }

    public void SetObjectiveText(string message)
    {
        if (objectiveText == null)
        {
            return;
        }

        objectiveText.text = "Objective: " + message;
    }

    public void ShowInteractionPrompt(string message)
    {
        if (interactionText == null)
        {
            return;
        }

        interactionText.text = message;
    }

    public void HideInteractionPrompt()
    {
        if (interactionText == null)
        {
            return;
        }

        interactionText.text = "";
    }

    public void ShowSystemMessage(string message, float duration)
    {
        if (systemMessageText == null)
        {
            return;
        }

        systemMessageText.text = message;
        systemMessageTimer = duration;
    }

    private void UpdateHealthText()
    {
        if (healthText == null)
        {
            return;
        }

        if (playerHealth == null)
        {
            healthText.text = "HP: -- / --";
            return;
        }

        healthText.text = "HP: " + playerHealth.currentHealth + " / " + playerHealth.maxHealth;
    }

    private void UpdateAmmoText()
    {
        if (ammoText == null)
        {
            return;
        }

        if (playerWeapon == null)
        {
            ammoText.text = "Ammo: -- / --";
            return;
        }

        ammoText.text = "Ammo: " + playerWeapon.currentAmmo + " / " + playerWeapon.reserveAmmo;
    }

    private void UpdateGameOverText()
    {
        if (gameOverText == null)
        {
            return;
        }

        if (playerHealth == null)
        {
            gameOverText.text = "";
            return;
        }

        if (playerHealth.currentHealth <= 0)
        {
            gameOverText.text = "YOU DIED";
        }
        else
        {
            gameOverText.text = "";
        }
    }

    private void UpdateSystemMessageTimer()
    {
        if (systemMessageText == null)
        {
            return;
        }

        if (systemMessageTimer <= 0f)
        {
            return;
        }

        systemMessageTimer -= Time.deltaTime;

        if (systemMessageTimer <= 0f)
        {
            systemMessageText.text = "";
        }
    }
}