using UnityEngine;

public class BossStaminaHUD : MonoBehaviour
{
    public CerberusHead shield;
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
        shown = Mathf.Lerp(shown, shield.ShieldNormalized, smoothing * Time.deltaTime);
        maskRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fullWidth * shown);
    }
}