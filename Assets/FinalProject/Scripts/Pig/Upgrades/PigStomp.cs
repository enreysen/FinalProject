using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PigStomp : MonoBehaviour
{
    public bool unlocked;
    public HintUI hintUI;
    public Transform visual;
    public LayerMask enemyLayer;
    public float staminaCost = 70f;

    [Header("Stomp Effect")]
    public float radius = 3f; // scales with size
    public float baseDamage = 2f;
    public float stunTime = 2;

    [Header("Visual")]
    public float jumpHeight = 1.2f; // scales with size
    public float riseTime = 0.25f;
    public float hangTime = 0.08f;
    public float slamTime = 0.07f;
    public float recoverTime = 0.15f;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip stompWindup;
    public AudioClip stompDown;
    public AudioClip unlockSound;


    //TODO: Add particle effect here later
    public bool IsStomping { get; private set; }

    PigGrowth growth;
    PigStamina stamina;
    StarterAssets.ThirdPersonController controller;
    Vector3 startPos;

    private void Awake()
    {
        growth = GetComponent<PigGrowth>();
        stamina = GetComponent<PigStamina>();
        controller = GetComponent<StarterAssets.ThirdPersonController>();
    }

    public void Unlock()
    {
        hintUI.Hint("Press Q to stomp and damage surrounding enemies. \n\nCosts stamina.", "Stomp Upgrade", 8f);
        soundTrigger.PlaySound(unlockSound);
        unlocked = true;
        GameProgress.Complete("Puzzle2"); // set the puzzle 2 to complete
    }

    private void Update()
    {
        if (!unlocked || IsStomping || controller.DialogueLocked || controller.MovementLocked) return;
        if (Keyboard.current.qKey.wasPressedThisFrame && stamina.TrySpend(staminaCost))
            StartCoroutine(StompRoutine());
    }

    private IEnumerator StompRoutine()
    {
        IsStomping = true;
        controller.MovementLocked = true;
        startPos = visual.localPosition;
        Vector3 top = startPos + Vector3.up * jumpHeight;

        // rise visual
        soundTrigger.PlaySound(stompWindup, startTime: 0.3f, duration: 2f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / riseTime)
        {
            visual.localPosition = Vector3.Lerp(startPos, top, 1f - (1f - t) * (1f - t));
            yield return null;
        }
        visual.localPosition = top;

        // hang in air
        yield return new WaitForSeconds(hangTime);

        // slam visual
        soundTrigger.PlaySound(stompDown, volume: 0.6f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / slamTime)
        {
            visual.localPosition = Vector3.Lerp(top, startPos, t * t);
            yield return null;
        }

        visual.localPosition = startPos;

        DealStomp();
        yield return new WaitForSeconds(recoverTime);
        End();
    }

    private void DealStomp()
    {
        float r = radius * growth.Size;
        float damage = baseDamage * Mathf.Lerp(0.7f, 1.5f, growth.Normalized);
        var hitBosses = new HashSet<CerberusHead>();


        // TODO: add slam effect here later

        foreach (var hit in Physics.OverlapSphere(transform.position, r, enemyLayer))
        {
            var worm = hit.GetComponentInParent<WormController>();
            if (worm != null)
            {
                worm.TakeDamage(damage);
                worm.Stun(stunTime);
                continue;
            }

            var boss = hit.GetComponentInParent<IBossDamageable>();
            if (boss == null) continue;

            var head = (boss as CerberusHead) ?? (boss as CerberusBody)?.head;
            if (head != null && !hitBosses.Add(head)) continue;

            damage = damage * 2f / hitBosses.Count; // divide damage equally among heads
            boss.Hit(damage, 0f);
        }
    }

    private void End()
    {
        controller.MovementLocked = false;
        IsStomping = false;
    }

    private void OnDisable()
    {
        if (!IsStomping) return;
        visual.localPosition = startPos;
        End();
    }

    private void OnDrawGizmosSelected()
    {
        float s = growth ? growth.Size : 1f;
        Gizmos.DrawWireSphere(transform.position, radius * s);
    }

}
