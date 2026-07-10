using UnityEngine;

public class SurvivalItemPickupVisual : MonoBehaviour
{
    [Header("Item Visual")]
    public SurvivalItemType itemType = SurvivalItemType.Bandage;
    public Renderer targetRenderer;
    public bool applyTemporaryColor = true;

    [Header("Motion")]
    public bool rotate = true;
    public float rotateSpeed = 45f;
    public bool bob = true;
    public float bobHeight = 0.08f;
    public float bobSpeed = 2f;

    private Vector3 startLocalPosition;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;

        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        if (applyTemporaryColor && targetRenderer != null)
        {
            targetRenderer.material.color = GetColor(itemType);
        }
    }

    private void Update()
    {
        if (rotate)
        {
            transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
        }

        if (bob)
        {
            Vector3 offset = Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
            transform.localPosition = startLocalPosition + offset;
        }
    }

    private Color GetColor(SurvivalItemType type)
    {
        switch (type)
        {
            case SurvivalItemType.Bandage:
                return new Color(0.9f, 0.85f, 0.75f);

            case SurvivalItemType.FirstAidKit:
                return new Color(0.8f, 0.05f, 0.05f);

            case SurvivalItemType.MedKit:
                return new Color(0.95f, 0.95f, 0.95f);

            case SurvivalItemType.Herb:
                return new Color(0.1f, 0.55f, 0.15f);

            case SurvivalItemType.Cloth:
                return new Color(0.7f, 0.7f, 0.65f);

            case SurvivalItemType.Alcohol:
                return new Color(0.2f, 0.55f, 0.95f);

            default:
                return Color.white;
        }
    }
}
