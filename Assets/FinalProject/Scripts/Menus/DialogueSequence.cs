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

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip dialogueSound;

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

        if (Active && npc)
        {
            Vector3 dir = npc.position - player.position;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.01f)
                player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(dir), 6f * Time.deltaTime);
        }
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
        if (lockMovement && controller)
        {
            controller.DialogueLocked = true;
            controller.CameraFocus = npc;
            StartCoroutine(FaceNpc());
        }

        yield return null;

        foreach (var line in lines)
        {
            float startSound = Random.Range(0f, 5f);
            soundTrigger.PlaySound(dialogueSound, startTime: startSound, duration: 2.2f, volume: 0.3f);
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
            yield return null;
        }

        ui.Hide();
        if (!controller && player) controller = player.GetComponent<StarterAssets.ThirdPersonController>();
        if (lockMovement && controller)
        {
            controller.DialogueLocked = false;
            controller.CameraFocus = null;

        }
        playing = Active = false;
        onFinished?.Invoke();
    }

    IEnumerator FaceNpc()
    {
        while (playing && npc && player)
        {
            if (controller) controller.FaceTowards(npc.position);

            Vector3 dir = npc.position - player.position;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.001f)
                player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(dir), 6f * Time.deltaTime);

            yield return null;
        }
    }
}