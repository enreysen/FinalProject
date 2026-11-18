using UnityEngine;

public class PigGrowth : MonoBehaviour
{
    public float minSize = 0.6f;
    public float maxSize = 2.5f;
    public float growSmoothing = 5;

    public float Size {get; private set;} = 1f;
    float targetSize = 1f;

    public void ChangeSize(float amount)
    {
        targetSize = Mathf.Clamp(targetSize + amount, minSize, maxSize);
        Debug.Log("Food eaten! Current Size: " + targetSize);
    }

    void Update()
    {
        // increase size smoothly instead of all at once
        Size = Mathf.Lerp(Size, targetSize, growSmoothing * Time.deltaTime);
        transform.localScale = Vector3.one * Size;
    }
}
