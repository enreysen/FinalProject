using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class DialogueSequence : MonoBehaviour
{
    [System.Serializable]
    public class Line
    {
        public string speaker = "Old Pig";
        [TextArea(2, 4)] public string text;
        public UnityEvent onShown;
    }

    public static bool Active { get; private set; }

    public Line[] lines;
    public DialogueUI ui;
    public float charsPerSecond = 60f;
    public bool lockMovement = true;
    public bool playOnce = true;

    [Header("NPC Interaction")]
    public bool startOnInteract;
    public Transform npc;
    public Transform player;
    public float interactRange = 3.5f;

    public UnityEvent onFinished;

    bool playing, played, wasNear;
    StarterAssets.ThirdPersonController controller;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Active = false;

    void OnDestroy()
    {
        if (playing) Active = false;
    }

    void Start()
    {
        if (player) controller = player.GetComponent<StarterAssets.ThirdPersonController>();
    }

    void Update()
    {
        if (!startOnInteract || playing || Active || !player) return;
        if (playOnce && played) return;

        bool near = Vector3.Distance(player.position, npc.position) <= interactRange;
        if (near != wasNear)
        {
            wasNear = near;
            if (ui) ui.SetPrompt(near);
        }

        if (near && Keyboard.current.eKey.wasPressedThisFrame) Play();
        //Debug.Log($"{name} near={near}");

    }

    void OnDisable()
    {
        if (wasNear && ui) ui.SetPrompt(false);
        wasNear = false;
    }

    public void Play()
    {
        if (playing || Active || (playOnce && played)) return;
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        playing = played = Active = true;
        wasNear = false;
        if (ui) ui.SetPrompt(false);
        if (lockMovement && controller) controller.MovementLocked = true;

        yield return null;

        foreach (var line in lines)
        {
            line.onShown?.Invoke();
            ui.Show(line.speaker, line.text);
            ui.bodyText.maxVisibleCharacters = 0;

            // typewriter style, pressing E will skip to end of dialogue
            for (float c = 0f; c < line.text.Length; c += charsPerSecond * Time.deltaTime)
            {
                ui.bodyText.maxVisibleCharacters = (int)c;
                if (Keyboard.current.eKey.wasPressedThisFrame) break;
                yield return null;
            }
            ui.bodyText.maxVisibleCharacters = 1000;

            yield return null;
            while (!Keyboard.current.eKey.wasPressedThisFrame) yield return null;
        }

        ui.Hide();
        if (lockMovement && controller) controller.MovementLocked = false;
        playing = Active = false;
        onFinished?.Invoke();
    }
}