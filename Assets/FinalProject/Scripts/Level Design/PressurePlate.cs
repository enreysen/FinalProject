using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SizePressurePlate : MonoBehaviour
{
    public Transform plateVisual; // visual for pressure plate moving down after being pressed
    public float pressDepth = 0.15f;
    public float pressTime = 0.3f;
    public float requiredNormalized = 0.95f;
    public bool stayPressed = true;

    public UnityEvent onPressed;
    public UnityEvent onReleased;

    Vector3 upPos, downPos;
    bool pressed;
    int pigInside;
    PigGrowth pig;
    Coroutine moving;

    void Awake()
    {
        plateVisual = transform;
        upPos = plateVisual.localPosition;
        downPos = upPos + Vector3.down * pressDepth;
    }

    void OnTriggerEnter(Collider other)
    {
        var growth = other.GetComponentInParent<PigGrowth>();
        if (growth == null) return;

        pig = growth;
        pigInside++;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PigGrowth>() == null) return;

        pigInside = Mathf.Max(0, pigInside - 1);
        if (pigInside == 0) pig = null;
    }

    void Update()
    {
        if (stayPressed && pressed) return;

        bool canPress = pig != null && pig.Normalized >= requiredNormalized;
        // if (pig == null) Debug.Log("Pig not found");
        // else Debug.Log("pig found");
        // if (pig != null && pig.Normalized < requiredNormalized) Debug.Log("too small");
        // else Debug.Log("opening");

        if (canPress == pressed) return;

        pressed = canPress;
        if (moving != null) StopCoroutine(moving);
        moving = StartCoroutine(MovePlate(pressed ? downPos : upPos));

        if (pressed)
        {
            onPressed?.Invoke();
        }
        else
        {
            onReleased?.Invoke();
        }
    }

    IEnumerator MovePlate(Vector3 target)
    {
        Vector3 start = plateVisual.localPosition;
        for (float t = 0f; t < 1f; t += Time.deltaTime / pressTime)
        {
            plateVisual.localPosition = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        plateVisual.localPosition = target;
    }
}