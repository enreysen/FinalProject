using System.Collections;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip track;
    [Range(0, 1)] public float volume = 0.4f;
    public float fadeIn = 2f;
    public float pausedVolumeScale = 0.2f;

    AudioSource src;
    bool fading = true;
    bool fadingOut;

    public void FadeOut(float seconds = 3f)
    {
        if (fadingOut) return;
        fadingOut = true;
        StartCoroutine(FadeOutRoutine(seconds));
    }

    IEnumerator FadeOutRoutine(float seconds)
    {
        float start = src.volume;
        for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
        {
            src.volume = Mathf.Lerp(start, 0f, t / seconds);
            yield return null;
        }
        src.volume = 0f;
        src.Stop();
    }

    void Start()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.clip = track;
        src.loop = true;
        src.spatialBlend = 0f;
        src.volume = 0f;
        src.Play();
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        for (float t = 0; t < fadeIn; t += Time.unscaledDeltaTime)
        {
            src.volume = Mathf.Lerp(0f, volume, t / fadeIn);
            yield return null;
        }
        src.volume = volume;
        fading = false;
    }

    void Update()
    {
        if (fading || fadingOut) return;
        float target = PauseMenu.Paused ? volume * pausedVolumeScale : volume;
        src.volume = Mathf.MoveTowards(src.volume, target, 2f * Time.unscaledDeltaTime);
    }
}