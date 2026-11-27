using UnityEngine;

public class BossHealthHUD : MonoBehaviour
{
    public CerberusHead health;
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
        shown = Mathf.Lerp(shown, health.HealthNormalized, smoothing * Time.deltaTime);
        maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fullWidth * shown);
    }
}