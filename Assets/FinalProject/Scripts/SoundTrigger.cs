using UnityEngine;
using System.Collections;

public class SoundTrigger : MonoBehaviour
{
    public AudioSource audioSource;
    Coroutine stopRoutine;
    public bool IsPlaying => audioSource.isPlaying;


    public void PlaySound(AudioClip soundEffect, float startTime = 0f, float duration = -1f, float volume = 1f)
    {
        if (stopRoutine != null) StopCoroutine(stopRoutine);

        audioSource.clip = soundEffect;
        audioSource.volume = volume;
        audioSource.time = Mathf.Clamp(startTime, 0f, soundEffect.length - 0.01f);
        audioSource.Play();

        if (duration < 0f) return;
        stopRoutine = StartCoroutine(StopAfterSeconds(duration));
    }

    IEnumerator StopAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        audioSource.Stop();
    }

    public void PlayLoop(AudioClip clip, float volume = 1f)
    {
        if (audioSource.isPlaying && audioSource.clip == clip && audioSource.loop) return; // already looping
        if (stopRoutine != null) StopCoroutine(stopRoutine);
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void StopSound()
    {
        if (stopRoutine != null) StopCoroutine(stopRoutine);
        audioSource.Stop();
        audioSource.loop = false;
    }
}
