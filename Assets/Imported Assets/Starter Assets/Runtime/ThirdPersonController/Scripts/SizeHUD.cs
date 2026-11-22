using UnityEngine;
using UnityEngine.UI;

public class SizeHUD : MonoBehaviour
{
    public PigGrowth growth;
    public Image fillImage;
    public float smoothing = 8f;
    public RectTransform pulseTarget;
    public float pulseAmount = 0.2f;
    public float returnSpeed = 8f;

    Vector3 baseScale;
    float pulse;
    float lastTarget;

    void Start()
    {
        fillImage.fillAmount = growth.Normalized;
        lastTarget = growth.TargetSize;

        if (pulseTarget == null) pulseTarget = transform as RectTransform;
        baseScale = pulseTarget.localScale;
    }

    void Update()
    {
        float target = growth.Normalized;
        fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, target, smoothing * Time.deltaTime);

        if (growth.TargetSize > lastTarget + 0.001f) // only pulse when size increases
            pulse = pulseAmount;

        lastTarget = growth.TargetSize;

        pulse = Mathf.Lerp(pulse, 0f, returnSpeed * Time.deltaTime);
        pulseTarget.localScale = baseScale * (1f + pulse);
    }
}