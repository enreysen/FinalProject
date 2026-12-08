using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISounds : MonoBehaviour
{
    public AudioSource source;
    public AudioClip clickClip;
    [Range(0, 1)] public float volume = 0.7f;

    void Start()
    {
        foreach (var b in GetComponentsInChildren<Button>(true))
        {
            b.onClick.AddListener(() => Play(clickClip));

            var trigger = b.gameObject.AddComponent<EventTrigger>();
            var e = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            trigger.triggers.Add(e);
        }
    }

    void Play(AudioClip clip)
    {
        if (clip && source) source.PlayOneShot(clip, volume);
    }
}