using UnityEngine;

public class PigGrowth : MonoBehaviour
{
    public float minSize = 0.6f;
    public float maxSize = 2.5f;
    public float growSmoothing = 5;

    [Range(0f, 1f)] public float startNormalized = 0.4f;

    public float Size { get; private set; }
    float targetSize;

    public AnimationCurve speedCurve = AnimationCurve.Linear(0f, 1.2f, 1f, 0.6f);
    public float TargetSize => targetSize;
    public float SpeedMultiplier => speedCurve.Evaluate(Normalized);

    // 0 is smallest, 1 is biggest (for UI and speed stuff)
    public float Normalized => Mathf.InverseLerp(minSize, maxSize, Size);

    // for pig walking animation
    Animator animator;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();

        float start = Mathf.Lerp(minSize, maxSize, startNormalized);
        Size = start;
        targetSize = start;
        transform.localScale = Vector3.one * Size;

        //Debug.Log("Start Growth: " + Normalized);
    }

    public void ChangeSize(float amount)
    {
        targetSize = Mathf.Clamp(targetSize + amount, minSize, maxSize);
    }

    public void SetSizeInstant(float value) // for between scenes
    {
        targetSize = Mathf.Clamp(value, minSize, maxSize);
        Size = targetSize;
    }

    void Update()
    {
        // increase size smoothly instead of all at once
        Size = Mathf.Lerp(Size, targetSize, growSmoothing * Time.deltaTime);
        transform.localScale = Vector3.one * Size;

        if (animator)
        {
            animator.SetFloat("AnimSpeed", SpeedMultiplier);
        }
    }
}