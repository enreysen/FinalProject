using UnityEngine;

public class HealthHUD : MonoBehaviour
{
    public PigHealth health;
    public RectTransform maskRect;
    public float smoothing = 8f;

    float fullWidth;
    float shown = 1f;

    void Start()
    {
        fullWidth = maskRect.rect.width;
    }

    void Update()
    {
        shown = Mathf.Lerp(shown, health.Normalized, smoothing * Time.deltaTime);
        maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fullWidth * shown);
    }
}