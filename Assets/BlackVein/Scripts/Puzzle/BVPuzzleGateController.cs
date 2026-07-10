using UnityEngine;
using UnityEngine.Events;

public class BVPuzzleGateController : MonoBehaviour
{
    [Header("Required Switches")]
    public BVPuzzleSwitch[] requiredSwitches;

    [Header("Gate")]
    public GameObject gateObject;
    public bool disableGateWhenOpened = true;
    public bool moveGateWhenOpened = false;
    public Vector3 openedLocalPositionOffset = new Vector3(0f, 3f, 0f);

    [Header("Messages")]
    public PlayerHUDController hudController;
    public string openedMessage = "Path opened.";

    [Header("Events")]
    public UnityEvent onGateOpened;

    private bool opened;
    private Vector3 closedLocalPosition;

    private void Awake()
    {
        if (gateObject == null)
        {
            gateObject = gameObject;
        }

        closedLocalPosition = gateObject.transform.localPosition;

        if (hudController == null)
        {
            hudController = FindFirstObjectByType<PlayerHUDController>();
        }
    }

    public void RefreshGateState()
    {
        if (opened) return;
        if (!AreAllSwitchesActivated()) return;

        OpenGate();
    }

    public bool AreAllSwitchesActivated()
    {
        if (requiredSwitches == null || requiredSwitches.Length == 0) return false;

        for (int i = 0; i < requiredSwitches.Length; i++)
        {
            if (requiredSwitches[i] == null || !requiredSwitches[i].IsActivated)
            {
                return false;
            }
        }

        return true;
    }

    public void OpenGate()
    {
        if (opened) return;

        opened = true;

        if (moveGateWhenOpened && gateObject != null)
        {
            gateObject.transform.localPosition = closedLocalPosition + openedLocalPositionOffset;
        }

        if (disableGateWhenOpened && gateObject != null)
        {
            gateObject.SetActive(false);
        }

        BVHudUtility.ShowSystemMessage(hudController, openedMessage, 2f);
        onGateOpened.Invoke();
    }
}
