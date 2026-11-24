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
    private bool dashing;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        input = GetComponent<StarterAssets.StarterAssetsInputs>();
        controller = GetComponent<StarterAssets.ThirdPersonController>();

        stamina = GetComponent<PigStamina>();
    }

    public void Unlock() => unlocked = true;

    private void Update()
    {
        if (!unlocked || dashing || Time.time < nextDash) return;
        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame && stamina.TrySpend(staminaCost)) StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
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
