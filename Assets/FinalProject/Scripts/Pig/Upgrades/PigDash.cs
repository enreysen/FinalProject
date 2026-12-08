using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PigDash : MonoBehaviour
{
    public bool unlocked;
    public float dashDistance = 2f;
    public float dashtime = 0.15f;
    public float cooldown = 0.25f;
    public float staminaCost = 30f;

    PigStamina stamina;

    private CharacterController cc;
    private StarterAssets.StarterAssetsInputs input;
    private StarterAssets.ThirdPersonController controller;
    private float nextDash;
    public bool dashing;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip dashSound;
    public AudioClip unlockSound;


    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        input = GetComponent<StarterAssets.StarterAssetsInputs>();
        controller = GetComponent<StarterAssets.ThirdPersonController>();

        stamina = GetComponent<PigStamina>();
    }

    public void Unlock()
    {
        unlocked = true;
        soundTrigger.PlaySound(unlockSound);
    }

    private void Update()
    {
        if (!unlocked || dashing || Time.time < nextDash || controller.DialogueLocked || controller.MovementLocked) return;
        if (Keyboard.current.fKey.wasPressedThisFrame && stamina.TrySpend(staminaCost)) StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        soundTrigger.PlaySound(dashSound, startTime: 0.5f, volume: 0.6f);

        dashing = true;

        Debug.Log("dashing!");

        nextDash = Time.time + cooldown;
        controller.MovementLocked = true;

        Vector3 dir = transform.forward;
        if (input.move != Vector2.zero)
        {
            float yaw = Camera.main.transform.eulerAngles.y;
            dir = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.move.x, 0f, input.move.y);
            transform.rotation = Quaternion.LookRotation(dir);

        }

        dir.Normalize();

        float dist = dashDistance * transform.localScale.x;
        for (float t = 0f; t < dashtime; t += Time.deltaTime)
        {
            cc.Move(dir * (dist / dashtime) * Time.deltaTime);
            yield return null;
        }

        controller.MovementLocked = false;
        dashing = false;
    }

    void OnDisable()
    {
        if (dashing) { controller.MovementLocked = false; dashing = false; }
    }
}
