using System.Collections;
using UnityEngine;

public class Gate : MonoBehaviour
{
    public float raiseHeight = 4f;
    public float raiseTime = 2.5f;
    public AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    //public AudioSource rumbleSound; TODO: add sound for door opening. should start and stop

    [Header("Shake while moving")]
    public float shakeAmount = 0.02f;

    Vector3 closedPos;
    Coroutine moving;
    public bool IsOpen { get; private set; }

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip gateMovingSound;
    void Awake() => closedPos = transform.position;

    public void Open() => Move(true);
    public void Close() => Move(false);

    void Move(bool open)
    {
        if (IsOpen == open) return;
        IsOpen = open;

        if (moving != null) StopCoroutine(moving);
        moving = StartCoroutine(MoveRoutine(open));
    }

    IEnumerator MoveRoutine(bool open)
    {
        soundTrigger.PlaySound(gateMovingSound, volume: 0.3f);
        Vector3 start = transform.position;
        Vector3 end = open ? closedPos + Vector3.up * raiseHeight : closedPos;
        float duration = raiseTime * Mathf.Max(0.1f, Vector3.Distance(start, end) / raiseHeight);

        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            Vector3 p = Vector3.Lerp(start, end, curve.Evaluate(t));
            p += new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * shakeAmount;
            transform.position = p;
            yield return null;
        }

        transform.position = end;
        moving = null;
    }
}