using System.Collections;
using UnityEngine;

public class BVRadioCallTrigger : MonoBehaviour
{
    [Header("Radio Lines")]
    public string speakerName = "Radio";
    [TextArea(1, 4)] public string[] lines;

    [Header("Timing")]
    public float firstLineDelay = 0f;
    public float lineDuration = 2.5f;
    public float gapBetweenLines = 0.25f;

    [Header("References")]
    public PlayerHUDController hudController;
    public SavablePickupItem savablePickup;

    [Header("Behaviour")]
    public bool triggerOnce = true;
    public bool disableAfterTrigger = true;

    private bool triggered;

    private void Awake()
    {
        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }

        if (savablePickup == null)
        {
            savablePickup = GetComponent<SavablePickupItem>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered && triggerOnce) return;
        if (other.GetComponentInParent<PlayerHealthController>() == null) return;

        triggered = true;
        StartCoroutine(PlayRadioCall());
    }

    private IEnumerator PlayRadioCall()
    {
        if (firstLineDelay > 0f)
        {
            yield return new WaitForSeconds(firstLineDelay);
        }

        if (lines != null)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    string message = speakerName + ": " + lines[i];
                    BVHudUtility.ShowSystemMessage(hudController, message, lineDuration);
                }

                yield return new WaitForSeconds(lineDuration + gapBetweenLines);
            }
        }

        if (savablePickup != null)
        {
            savablePickup.MarkCollected();
        }

        if (disableAfterTrigger)
        {
            gameObject.SetActive(false);
        }
    }
}
