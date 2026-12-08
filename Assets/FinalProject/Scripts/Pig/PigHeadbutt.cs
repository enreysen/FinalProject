using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PigHeadbutt : MonoBehaviour
{
    public Transform attackPoint; // empty child at the snout
    public float attackRadius = 0.8f; // radius at size 1
    public LayerMask enemyLayer;
    public float baseDamage = 1f;
    public float cooldown = 1f;

    [Header("Headbutt")]
    public Transform visual;
    public float windUpTime = 0.15f;
    public float strikeTime = 0.08f;
    public float recoverTime = 0.2f;
    public float windUpDistance = 0.25f;
    public float strikeDistance = 0.5f;
    public float windUpTilt = 10f;
    public Vector3 forwardAxis = Vector3.forward;
    public StarterAssets.ThirdPersonController controller;

    private bool isAttacking;
    private Vector3 startPos;
    private Quaternion startRot;
    private PigGrowth growth;
    private float nextAttackTime;
    private PigFoodShoot shoot;
    public LayerMask wallMask;
    public float wallDistance = 0.5f;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip headbutt;


    private void Awake()
    {
        growth = GetComponent<PigGrowth>();
        controller = GetComponent<StarterAssets.ThirdPersonController>();
        shoot = GetComponent<PigFoodShoot>();

    }

    private void Update()
    {
        if (controller.DialogueLocked || controller.MovementLocked) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime && !shoot.aiming)
        {
            nextAttackTime = Time.time + cooldown;
            Attack();
        }
    }

    private void Attack()
    {
        if (isAttacking || WallInFront()) return;
        StartCoroutine(HeadbuttRoutine());
    }

    bool WallInFront()
    {
        float scale = transform.localScale.x;
        Vector3 origin = transform.position + Vector3.up * (0.5f * scale);
        Vector3 dir = transform.forward;
        float dist = (wallDistance + strikeDistance) * scale;

        Debug.DrawRay(origin, dir * dist, Color.red);
        bool hit = Physics.SphereCast(origin, 0.25f * scale, dir, out var info, dist, wallMask, QueryTriggerInteraction.Ignore);
        if (hit) Debug.Log("Wall hit: " + info.collider.name);
        return hit;
    }

    private void DealDamage()
    {
        float r = attackRadius * growth.Size; // snout area (grows based on size)
        float damage = baseDamage * Mathf.Lerp(0.7f, 1.5f, growth.Normalized); // damage changes based on size
        var hitBosses = new HashSet<CerberusHead>();
        bool hasHit = false;

        foreach (var hit in Physics.OverlapSphere(attackPoint.position, r, enemyLayer))
        {
            var worm = hit.GetComponentInParent<WormController>();
            if (worm != null) { worm.TakeDamage(damage); hasHit = true; }

            var boss = hit.GetComponentInParent<IBossDamageable>();
            if (boss == null) continue;

            var head = (boss as CerberusHead) ?? (boss as CerberusBody)?.head;
            if (head != null && !hitBosses.Add(head)) continue;

            boss.Hit(damage * 0.5f, damage * 0.25f);
            hasHit = true;
        }

        if (!hasHit) soundTrigger.PlaySound(headbutt, startTime: .2f, duration: 0.5f, volume: 0.5f);

    }

    IEnumerator HeadbuttRoutine()
    {
        isAttacking = true;
        controller.MovementLocked = true;
        startPos = visual.localPosition;
        startRot = visual.localRotation;
        Vector3 facing = startRot * forwardAxis;

        Vector3 back = startPos - facing * windUpDistance;
        Vector3 front = startPos + facing * strikeDistance;
        Quaternion tilted = startRot * Quaternion.Euler(-windUpTilt, 0f, 0f);

        // wind up visual
        for (float t = 0f; t < 1f; t += Time.deltaTime / windUpTime)
        {
            float e = Mathf.SmoothStep(0f, 1f, t);
            visual.localPosition = Vector3.Lerp(startPos, back, e);
            visual.localRotation = Quaternion.Slerp(startRot, tilted, e);
            yield return null;
        }

        // strike visual
        for (float t = 0f; t < 1f; t += Time.deltaTime / strikeTime)
        {
            visual.localPosition = Vector3.Lerp(back, front, t * t);
            visual.localRotation = Quaternion.Slerp(tilted, startRot, t);
            yield return null;
        }
        DealDamage();
        // recover visual
        for (float t = 0f; t < 1f; t += Time.deltaTime / recoverTime)
        {
            visual.localPosition = Vector3.Lerp(front, startPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        ResetVisual(); // reset after headbutt
    }

    private void ResetVisual()
    {
        visual.localPosition = startPos;
        visual.localRotation = startRot;
        isAttacking = false;
        controller.MovementLocked = false;
    }

    private void OnDisable()
    {
        if (visual != null) ResetVisual();
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        float s = growth ? growth.Size : 1f;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius * s);
    }
}