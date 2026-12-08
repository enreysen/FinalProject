using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum HeadState
{
    Idle,
    WindUp,
    Attacking,
    Recover,
    Stunned,
    Dead,
}

public class CerberusHead : MonoBehaviour
{
    public Transform player;
    public Animator animator;
    public GameObject slamIndicator;
    public Transform body;
    public float facingOffset = 0f;
    public float pitchOffset = 0f;
    public float maxPitch = 30f;
    public bool aimDown = true;
    public Transform knockbackPoint;

    [Header("Director Settings")]
    public bool busy;
    private Coroutine current;
    private int lastAttackIndex = -1;
    public bool CanAttack => !busy && (State == HeadState.Idle);

    [Header("Sound Effects")]
    public SoundTrigger soundTriggerHead;
    public SoundTrigger soundTriggerSlam;
    public SoundTrigger soundTriggerDeath;
    public SoundTrigger soundTriggerBody;
    public AudioClip roarSound;
    public AudioClip grabSound;
    public AudioClip lavaSound;
    public AudioClip slamRecoverSound;
    public AudioClip slamDownWoosh;
    public AudioClip slamImpactSound;
    public AudioClip shieldHitSound;
    public AudioClip healthHitSound;
    public AudioClip deathSound;

    [Header("Health & Shield")]
    public System.Action<CerberusHead> onDied;
    public float maxShield = 10f;
    public float maxHealth = 10f;
    public float Shield { get; private set; }
    public float Health { get; private set; }
    public bool ShieldBroken => Shield <= 0f;
    public bool IsDead => State == HeadState.Dead;
    public float ShieldNormalized => Shield / maxShield;
    public float HealthNormalized => Health / maxHealth;

    [Header("Slam")]
    public float slamWidth = 3f;
    public float slamHeight = 5f;
    public float slamLength = 50f;
    public float slamDamge = 1f;
    public float recoverTime = 1.5f;
    public float slamHitWindow = 0.25f;
    public float slamStartDelay = 0.1f;

    public HeadState State { get; private set; } = HeadState.Idle;
    Vector3 lockedTarget;
    private bool windUpDone;

    [Header("Grab")]
    public Transform grabPoint;
    public float grabRadius = 1.2f;
    public float grabWindUp = 0.45f;
    public float grabDamage = 1f;
    public float grabHitWindow = 5f;

    [Header("Lava Puke")]
    public Transform mouthPoint;
    public ParticleSystem lavaSpray;
    public GameObject firePatchPrefab;
    public float pukeWindUp = 1f;
    public float pukeDuration = 1.2f;
    public float pukeRange = 8f;
    public float pukeAngle = 40f;
    public float pukeDamage = 1f;
    public int firePatchCount = 6;
    public float pukeRecover = 2f;
    public LayerMask groundMask;

    [Header("Stun")]
    public float slamClipLength = 2.25f;
    public float unStunTime = 10f;
    public System.Action<CerberusHead> onRecovered;

    [Header("Pressure")] // to keep track of if player is attacking a certain body
    public float pressureDecay = 0.1f;
    public float pressureThreshold = 3f; // other heads will directly attack player with slam past this point
    public float pressure;
    public bool UnderPressure => pressure >= pressureThreshold;


    private void Awake()
    {
        Shield = maxShield;
        Health = maxHealth;
    }

    private void Start()
    {
        if (slamIndicator) slamIndicator.SetActive(false);
        FacePlayer();
        soundTriggerHead.PlaySound(roarSound, startTime: 0.3f);
    }

    private void Update()
    {
        pressure = Mathf.Max(0f, pressure - pressureDecay * Time.deltaTime);
        if (State == HeadState.Idle) FacePlayer();
        //Debug.Log(pressure);
    }

    public IEnumerator PerformAttack(bool isOnlySlam = false)
    {
        busy = true;
        int pick = 0; // slam

        if (!isOnlySlam) // never repeat the same attack twice and attack weight determined by distance
        {
            float dist = Vector3.Distance(player.position, body.position);
            var options = new List<int> { 0, 1, 2 }; // 0 slam, 1 grab, 2 puke
            options.Remove(lastAttackIndex);
            pick = options[Random.Range(0, options.Count)];
            if (dist < 6f && options.Contains(1) && Random.value < 0.5f) pick = 1;   // closer: favor grab
            if (dist > 10f && options.Contains(2) && Random.value < 0.5f) pick = 0;  // farther: favor slams
        }

        lastAttackIndex = pick; // only slam when player is pressuring a head

        current = StartCoroutine(RunAttack(pick));
        yield return current;
        busy = false;
    }

    IEnumerator RunAttack(int pick)
    {
        if (pick == 0) yield return Slam();
        else if (pick == 1) yield return Grab();
        else yield return LavaPuke();
        if (State != HeadState.Stunned && State != HeadState.Dead) State = HeadState.Idle;
    }

    public void TakeShieldDamage(float amount)
    {
        if (IsDead || ShieldBroken) return;
        //Debug.Log("Taking Shield damage");


        if (amount > 0) soundTriggerBody.PlaySound(shieldHitSound, volume: 0.2f);

        Shield = Mathf.Max(0f, Shield - amount);

        if (Shield <= 0f) BreakShield();
    }

    public void TakeHealthDamage(float amount)
    {
        if (IsDead || !ShieldBroken) return;

        // Debug.Log("Taking health damage");
        if (amount > 0) soundTriggerHead.PlaySound(healthHitSound, volume: 0.2f);

        Health = Mathf.Max(0f, Health - amount);

        if (Health <= 0f) Die();
    }

    public void Hit(float shieldDamage, float healthDamage)
    {
        pressure += 1f;
        if (ShieldBroken) TakeHealthDamage(healthDamage);
        else TakeShieldDamage(shieldDamage);
    }

    public void ClearPressure() => pressure = 0f;

    private void BreakShield()
    {
        if (State == HeadState.Stunned) return;
        StopAllCoroutines(); // stop running attack
        busy = false;

        if (lavaSpray) lavaSpray.Stop();

        State = HeadState.Stunned;
        if (animator)
        {
            animator.speed = 1f;
            // reset trigger of whatever animation is playing
            foreach (var t in new[] { "SlamWindUp", "Slam", "GrabWindUp", "Grab", "LavaPuke" }) animator.ResetTrigger(t);

            animator.Play("Idle", 0, 0f); // clear pose of attack
            body.rotation = Quaternion.Euler(0f, 180f, 0f);
            animator.SetTrigger("Slam");
            StartCoroutine(FreezeOnGround(slamClipLength, unStunTime));
        }
    }

    IEnumerator FreezeOnGround(float delay, float unStun)
    {

        yield return new WaitForSeconds(delay);
        if (State == HeadState.Stunned) animator.speed = 0f;
        yield return new WaitForSeconds(unStun);

        animator.speed = 1f;
        Shield = Health;
        State = HeadState.Idle;
        busy = false;
        onRecovered?.Invoke(this);
    }

    private void Die()
    {
        foreach (var col in body.GetComponentsInChildren<Collider>())
            col.enabled = false;

        animator.speed = 1f;
        Debug.Log("Death");

        soundTriggerDeath.PlaySound(deathSound);

        StopAllCoroutines();
        State = HeadState.Dead;
        if (animator) animator.SetTrigger("Die");
        onDied?.Invoke(this);
    }

    private IEnumerator Slam()
    {
        // wind up so player can dodge
        windUpDone = false;
        //Debug.Log("SLAM WIND UP");
        State = HeadState.WindUp;
        lockedTarget = player.position;
        if (animator) animator.SetTrigger("SlamWindUp");
        // if (slamIndicator) TODO: add indicator later
        // {
        //     slamIndicator.transform.position = new Vector3(lockedTarget.x, lockedTarget.y + 0.05f, lockedTarget.z);
        //     slamIndicator.transform.localScale = new Vector3(slamRadius * 2f, 0.02f, slamRadius * 2f);
        //     slamIndicator.SetActive(true);
        // }

        float timeout = Time.time + 3f;
        while (!windUpDone && Time.time < timeout)
        {
            FacePlayer();
            yield return null;
        }

        // slam down
        //Debug.Log("SLAM DOWN");
        State = HeadState.Attacking;
        if (animator) animator.SetTrigger("Slam");

        soundTriggerHead.PlaySound(slamDownWoosh, startTime: 0.5f, duration: 1.5f, volume: 0.7f);

        yield return new WaitForSeconds(slamStartDelay);

        soundTriggerSlam.PlaySound(slamImpactSound, duration: 1f);

        float end = Time.time + slamHitWindow;
        while (Time.time < end)
        {
            if (TrySlamHit()) break;
            //Debug.Log("try slam");
            yield return null;
        }

        // recover
        //Debug.Log("Recover");
        State = HeadState.Recover;
        if (slamIndicator) slamIndicator.SetActive(false);
        soundTriggerHead.PlaySound(slamRecoverSound, startTime: 0.3f, volume: 0.3f);
        soundTriggerBody.PlaySound(slamRecoverSound, startTime: 0.3f, volume: 0.3f);
        yield return new WaitForSeconds(recoverTime);
    }

    private bool TrySlamHit()
    {
        Vector3 center = new Vector3(lockedTarget.x, lockedTarget.y + 0.5f, lockedTarget.z);

        // kill worms on impact
        foreach (var hit in Physics.OverlapBox(center, new Vector3(slamWidth, slamHeight, slamLength), body.rotation))
        {
            var worm = hit.GetComponentInParent<WormController>();
            if (worm != null) worm.Death();
        }

        foreach (var hit in Physics.OverlapBox(center, new Vector3(slamWidth, slamHeight, slamLength), body.rotation))
        {
            var health = hit.GetComponentInParent<PigHealth>();
            if (health)
            {
                health.TakeDamage(slamDamge);

                // pig knockback
                Vector3 side = Vector3.Cross(Vector3.up, body.forward);
                Vector3 away = (player.position - lockedTarget).normalized;
                health.Knockback((side + away * 0.5f).normalized);
                //Debug.Log("SLAM HIT");
                return true;
            }
        }
        return false;
    }

    private IEnumerator Grab()
    {
        State = HeadState.WindUp;
        if (animator) animator.SetTrigger("GrabWindUp");

        for (float t = 0f; t < grabWindUp; t += Time.deltaTime)
        {
            FacePlayer();
            yield return null;
        }

        soundTriggerHead.PlaySound(grabSound, volume: 0.7f);

        State = HeadState.Attacking;
        if (animator) animator.SetTrigger("Grab");

        float end = Time.time + grabHitWindow;
        while (Time.time < end)
        {
            if (TryGrabHit()) break;
            yield return null;
        }
    }

    bool TryGrabHit()
    {
        // kill worms on impact
        foreach (var hit in Physics.OverlapSphere(grabPoint.position, grabRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            var worm = hit.GetComponentInParent<WormController>();
            if (worm != null) worm.Death();
        }

        foreach (var hit in Physics.OverlapSphere(grabPoint.position, grabRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            var health = hit.GetComponentInParent<PigHealth>();
            if (health)
            {
                health.TakeDamage(grabDamage);
                return true;
            }
        }
        return false;
    }

    private IEnumerator LavaPuke()
    {

        State = HeadState.Attacking;
        if (animator) animator.SetTrigger("LavaPuke");

        //Debug.Log("LAVA PUKE WINDUP");
        State = HeadState.WindUp;
        for (float t = 0f; t < pukeWindUp; t += Time.deltaTime)
        {
            FacePlayer();
            yield return null;
        }
        //Debug.Log("LAVA PUKE ATTACK");

        if (lavaSpray) lavaSpray.Play();
        soundTriggerHead.PlaySound(lavaSound, startTime: 2f);

        float nextPatch = 0f;
        int spawned = 0;
        float interval = pukeDuration / Mathf.Max(1, firePatchCount);

        for (float t = 0f; t < pukeDuration; t += Time.deltaTime)
        {
            TryLavaHit();

            if (spawned < firePatchCount && t >= nextPatch)
            {
                SpawnFirePatch();
                //Debug.Log("Spawned Firepatch");
                spawned++;
                nextPatch += interval;
            }
            yield return null;
        }

        //Debug.Log("LAVA PUKE RECOVER");

        if (lavaSpray) lavaSpray.Stop();
        State = HeadState.Recover;
        yield return new WaitForSeconds(pukeRecover);
    }

    private bool TryLavaHit()
    {
        Vector3 to = player.position - mouthPoint.position;
        to.y = 0f;
        if (to.magnitude > pukeRange) return false;
        if (Vector3.Angle(body.forward, to) > pukeAngle) return false;

        var health = player.GetComponentInParent<PigHealth>();
        if (!health) return false;
        health.TakeDamage(pukeDamage);
        return true;
    }

    void SpawnFirePatch()
    {
        float angle = Random.Range(-pukeAngle, pukeAngle);
        float dist = Random.Range(pukeRange * 0.3f, pukeRange);

        Vector3 dir = Quaternion.Euler(0f, angle, 0f) * body.forward;
        Vector3 pos = mouthPoint.position + dir * dist;

        Vector3 origin = new Vector3(pos.x, mouthPoint.position.y + 5f, pos.z);
        if (!Physics.Raycast(origin, Vector3.down, out var hit, 40f, groundMask, QueryTriggerInteraction.Ignore))
            return;

        Instantiate(firePatchPrefab, hit.point + Vector3.up * 0.05f, Quaternion.identity);
    }
    private void FacePlayer()
    {
        Vector3 d = player.position - body.position;
        Vector3 flat = new Vector3(d.x, 0f, d.z);
        if (flat.sqrMagnitude < 0.01f) return;

        Quaternion yaw = Quaternion.LookRotation(flat) * Quaternion.Euler(0f, facingOffset, 0f);

        // pitch toward the player's height
        float pitch = 0f;
        if (aimDown)
        {
            pitch = Mathf.Atan2(-d.y, flat.magnitude) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        }

        Quaternion target = yaw * Quaternion.Euler(pitch + pitchOffset, 0f, 0f);
        body.rotation = Quaternion.Slerp(body.rotation, target, 8f * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(Application.isPlaying ? lockedTarget : transform.position, slamRadius);
        Gizmos.DrawWireCube(Application.isPlaying ? lockedTarget : transform.position, new Vector3(slamWidth, slamHeight, slamLength));
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(grabPoint.position, grabRadius);


        if (mouthPoint)
        {
            Gizmos.color = new Color(1f, 0.4f, 0f);
            Gizmos.DrawRay(mouthPoint.position, Quaternion.Euler(0, pukeAngle, 0) * body.forward * pukeRange);
            Gizmos.DrawRay(mouthPoint.position, Quaternion.Euler(0, -pukeAngle, 0) * body.forward * pukeRange);
        }

    }
}
