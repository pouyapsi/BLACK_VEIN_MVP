using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeaponController : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public PlayerHUDController hudController;

    [Header("Weapon Settings")]
    public float range = 50f;
    public float fireCooldown = 0.25f;
    public int damage = 25;

    [Header("Ammo Settings")]
    public int maxAmmo = 12;
    public int currentAmmo = 12;
    public int reserveAmmo = 24;
    public int maxReserveAmmo = 60;

    [Header("Shiva Subtitle Messages")]
    public string emptyMagazineMessage = "Shiva: Gotta reload.";
    public string noAmmoMessage = "Shiva: I'm out.";
    public float messageDuration = 2f;
    public float messageCooldown = 1.25f;

    private float fireCooldownTimer;
    private float messageCooldownTimer;

    private void Update()
    {
        UpdateCooldowns();

        if (ReadFirePressed())
        {
            TryFire();
        }

        if (ReadReloadPressed())
        {
            Reload();
        }
    }

    public void AddReserveAmmo(int amount)
    {
        reserveAmmo += amount;

        if (reserveAmmo > maxReserveAmmo)
        {
            reserveAmmo = maxReserveAmmo;
        }

        Debug.Log("Ammo added. Reserve ammo = " + reserveAmmo);
    }

    private void UpdateCooldowns()
    {
        if (fireCooldownTimer > 0f)
        {
            fireCooldownTimer -= Time.deltaTime;
        }

        if (messageCooldownTimer > 0f)
        {
            messageCooldownTimer -= Time.deltaTime;
        }
    }

    private void TryFire()
    {
        if (fireCooldownTimer > 0f)
        {
            return;
        }

        if (currentAmmo <= 0)
        {
            if (reserveAmmo > 0)
            {
                ShowWeaponMessage(emptyMagazineMessage);
                Debug.Log("Service Pistol: Empty magazine. Reload needed.");
            }
            else
            {
                ShowWeaponMessage(noAmmoMessage);
                Debug.Log("Service Pistol: No ammo left.");
            }

            return;
        }

        Fire();
    }

    private void Fire()
    {
        fireCooldownTimer = fireCooldown;
        currentAmmo--;

        Debug.Log("Service Pistol: Bang! Ammo left = " + currentAmmo);

        if (playerCamera == null)
        {
            Debug.LogWarning("PlayerWeaponController: Player Camera is not assigned.");
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        ProcessShot(ray);
    }

    private void ProcessShot(Ray ray)
    {
        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            range,
            ~0,
            QueryTriggerInteraction.Collide
        );

        if (hits.Length == 0)
        {
            Debug.Log("Shot missed.");
            return;
        }

        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        DamageableTarget fallbackTarget = null;
        RaycastHit fallbackHit = new RaycastHit();

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.root == transform.root)
            {
                continue;
            }

            DamageHitbox damageHitbox = hit.collider.GetComponentInParent<DamageHitbox>();

            if (damageHitbox != null)
            {
                damageHitbox.ApplyDamage(damage);
                return;
            }

            DamageableTarget damageableTarget = hit.collider.GetComponentInParent<DamageableTarget>();

            if (damageableTarget != null)
            {
                if (fallbackTarget == null)
                {
                    fallbackTarget = damageableTarget;
                    fallbackHit = hit;
                }

                continue;
            }

            if (!hit.collider.isTrigger)
            {
                if (fallbackTarget != null)
                {
                    ApplyHeightBasedDamage(fallbackTarget, fallbackHit.point, damage);
                    return;
                }

                Debug.Log("Shot blocked by: " + hit.collider.gameObject.name);
                return;
            }
        }

        if (fallbackTarget != null)
        {
            ApplyHeightBasedDamage(fallbackTarget, fallbackHit.point, damage);
        }
    }

    private void ApplyHeightBasedDamage(DamageableTarget target, Vector3 hitPoint, int baseDamage)
    {
        if (target == null)
        {
            return;
        }

        Bounds targetBounds;

        if (!TryGetTargetBounds(target, out targetBounds))
        {
            Debug.Log("Approx Hit Zone: Torso | Final Damage: " + baseDamage);
            target.TakeDamage(baseDamage);
            return;
        }

        float normalizedHeight = Mathf.InverseLerp(
            targetBounds.min.y,
            targetBounds.max.y,
            hitPoint.y
        );

        string zoneName = "Torso";
        float multiplier = 1f;

        if (normalizedHeight >= 0.72f)
        {
            zoneName = "Head";
            multiplier = 2f;
        }
        else if (normalizedHeight <= 0.35f)
        {
            zoneName = "Legs";
            multiplier = 0.65f;
        }

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * multiplier));

        Debug.Log(
            "Approx Hit Zone: " + zoneName +
            " | Height: " + normalizedHeight.ToString("0.00") +
            " | Base Damage: " + baseDamage +
            " | Final Damage: " + finalDamage
        );

        target.TakeDamage(finalDamage);
    }

    private bool TryGetTargetBounds(DamageableTarget target, out Bounds bounds)
    {
        Collider[] colliders = target.GetComponentsInChildren<Collider>();

        bool hasBounds = false;
        bounds = new Bounds(target.transform.position, Vector3.zero);

        foreach (Collider collider in colliders)
        {
            if (collider == null)
            {
                continue;
            }

            if (!hasBounds)
            {
                bounds = collider.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(collider.bounds);
            }
        }

        if (hasBounds)
        {
            return true;
        }

        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
            {
                continue;
            }

            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        return hasBounds;
    }

    private void Reload()
    {
        if (currentAmmo >= maxAmmo)
        {
            Debug.Log("Service Pistol: Magazine already full.");
            return;
        }

        if (reserveAmmo <= 0)
        {
            ShowWeaponMessage(noAmmoMessage);
            Debug.Log("Service Pistol: No reserve ammo.");
            return;
        }

        int missingAmmo = maxAmmo - currentAmmo;
        int ammoToLoad = Mathf.Min(missingAmmo, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        Debug.Log("Service Pistol: Reloaded. Magazine = " + currentAmmo + ", Reserve = " + reserveAmmo);
    }

    private void ShowWeaponMessage(string message)
    {
        if (messageCooldownTimer > 0f)
        {
            return;
        }

        messageCooldownTimer = messageCooldown;

        if (hudController != null)
        {
            hudController.ShowSystemMessage(message, messageDuration);
        }
    }

    private bool ReadFirePressed()
    {
        bool firePressed = false;

        if (Mouse.current != null)
        {
            firePressed = Mouse.current.leftButton.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            firePressed = firePressed || gamepad.rightTrigger.wasPressedThisFrame;
        }

        return firePressed;
    }

    private bool ReadReloadPressed()
    {
        bool reloadPressed = false;

        if (Keyboard.current != null)
        {
            reloadPressed = Keyboard.current.rKey.wasPressedThisFrame;
        }

        Gamepad gamepad = GetActiveGamepad();

        if (gamepad != null)
        {
            reloadPressed = reloadPressed || gamepad.buttonWest.wasPressedThisFrame;
        }

        return reloadPressed;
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