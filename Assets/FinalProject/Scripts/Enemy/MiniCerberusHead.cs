using System.Collections;
using UnityEngine;

public enum MiniHeadState
{
    Idle,
    WindUp,
    Attacking,
    Recover,
    Stunned,
    Dead,
}

public class MiniCerberusHead : MonoBehaviour
{
    public Puzzle3 puzzle3;
    public Transform player;
    public Animator animator;
    public Transform body;
    public float facingOffset = 0f;
    public float pitchOffset = 0f;
    public float maxPitch = 30f;
    public bool aimDown = true;
    [Header("Sound Effects")]
    public SoundTrigger soundTriggerHead;
    public SoundTrigger soundTriggerSlam;
    public SoundTrigger soundTriggerDeath;
    public SoundTrigger soundTriggerBody;
    public AudioClip roarSound;
    public AudioClip grabSound;
    public AudioClip slamRecoverSound;
    public AudioClip slamDownWoosh;
    public AudioClip slamImpactSound;
    public AudioClip shieldHitSound;
    public AudioClip healthHitSound;
    public AudioClip deathSound;

    [Header("Health & Shield")]
    public System.Action<MiniCerberusHead> onDied;
    public float maxShield = 1;
    public float maxHealth = 1f;
    public float Shield { get; private set; }
    public float Health { get; private set; }
    public bool ShieldBroken => Shield <= 0f;
    public bool IsDead => State == MiniHeadState.Dead;


    public MiniHeadState State { get; private set; } = MiniHeadState.Idle;

    [Header("Grab")]
    Vector2 attackInterval = new Vector2(1f, 2f);
    public Transform grabPoint;
    public float grabRadius = 1.2f;
    public float grabWindUp = 0.45f;
    public float grabDamage = 1f;
    public float grabHitWindow = 5f;

    [Header("Stun")]
    public float slamClipLength = 2.25f;
    public float unStunTime = 10f;
    public System.Action<MiniCerberusHead> onRecovered;

    [Header("Start Animation")]
    //public Vector3 StartPosition;
    public float targetStartHeight;
    public float riseSpeed = 1;
    bool reachedTarget = false;

    [Header("Death Animation")]
    public float targetDeathHeight;
    public float lowerSpeed = 1;
    int alive;

    private void Awake()
    {
        if (player == null)
        {
            var pig = FindAnyObjectByType<PigHealth>();
            if (pig) player = pig.transform;
        }

        Shield = maxShield;
        Health = maxHealth;
    }

    private void Start()
    {
        if (puzzle3 == null) puzzle3 = FindAnyObjectByType<Puzzle3>();
        StartCoroutine(MoveHeight(targetStartHeight, riseSpeed));
        FacePlayer();
        soundTriggerHead.PlaySound(roarSound, startTime: 0.1f);
    }

    private void Update()
    {
        if (State == MiniHeadState.Idle) FacePlayer();
    }
    private IEnumerator MoveHeight(float height, float speed)
    {
        Vector3 target = new Vector3(body.position.x, height, body.position.z);

        while (Vector3.Distance(body.position, target) > 0.01f)
        {
            //Debug.Log("rising");
            body.position = Vector3.MoveTowards(body.position, target, speed * Time.deltaTime);
            yield return null;
        }

        body.position = target;
        reachedTarget = true;
        StartCoroutine(Loop());
    }
    private IEnumerator Loop()
    {
        while (State != MiniHeadState.Dead)
        {
            if (reachedTarget)
            {
                State = MiniHeadState.Idle;
                float wait = Random.Range(attackInterval.x, attackInterval.y);

                for (float t = 0f; t < wait; t += Time.deltaTime)
                {
                    FacePlayer();
                    yield return null;
                }

                yield return Grab();
            }
        }
    }
    public void TakeShieldDamage(float amount)
    {
        if (IsDead || ShieldBroken) return;
        Debug.Log("Taking Shield damage");

        Shield = Mathf.Max(0f, Shield - amount);

        if (amount > 0) soundTriggerBody.PlaySound(shieldHitSound, volume: 0.2f);

        if (Shield <= 0f) BreakShield();
    }

    public void TakeHealthDamage(float amount)
    {
        if (IsDead || !ShieldBroken) return;

        Debug.Log("Taking health damage");

        if (amount > 0) soundTriggerHead.PlaySound(healthHitSound, volume: 0.6f);

        Health = Mathf.Max(0f, Health - amount);

        if (Health <= 0f) Die();
    }

    public void Hit(float shieldDamage, float healthDamage)
    {
        if (ShieldBroken) TakeHealthDamage(healthDamage);
        else TakeShieldDamage(shieldDamage);
    }

    private void BreakShield()
    {
        if (State == MiniHeadState.Stunned) return;
        StopAllCoroutines(); // stop running attack

        State = MiniHeadState.Stunned;
        if (animator)
        {
            animator.speed = 1f;
            // reset trigger of whatever animation is playing
            foreach (var t in new[] { "SlamWindUp", "Slam", "GrabWindUp", "Grab", "LavaPuke" }) animator.ResetTrigger(t);

            animator.Play("Idle", 0, 0f); // clear pose of attack
            animator.SetTrigger("Slam");
            StartCoroutine(FreezeOnGround(slamClipLength, unStunTime));
        }
    }

    IEnumerator FreezeOnGround(float delay, float unStun)
    {
        soundTriggerHead.PlaySound(slamDownWoosh, startTime: 0.5f, duration: 1.5f, volume: 0.3f);
        yield return new WaitForSeconds(delay);

        soundTriggerSlam.PlaySound(slamImpactSound, startTime: 0.5f, duration: 1f, volume: 0.5f);
        if (State == MiniHeadState.Stunned) animator.speed = 0f;

        yield return new WaitForSeconds(unStun);

        soundTriggerHead.PlaySound(slamRecoverSound, startTime: 0.3f, volume: 0.3f);
        soundTriggerBody.PlaySound(slamRecoverSound, startTime: 0.3f, volume: 0.3f);

        animator.speed = 1f;
        Shield = Health;
        State = MiniHeadState.Idle;
        onRecovered?.Invoke(this);
    }

    private void Die()
    {
        foreach (var col in body.GetComponentsInChildren<Collider>())
            col.enabled = false;

        animator.speed = 1f;
        Debug.Log("Death");
        //body.position = new Vector3(body.position.x, -1.5f, body.position.z);
        soundTriggerDeath.PlaySound(deathSound, volume: 0.5f);

        StopAllCoroutines();
        State = MiniHeadState.Dead;
        if (animator) animator.SetTrigger("Die");
        puzzle3.OnHeadDied();
    }

    private IEnumerator Grab()
    {
        State = MiniHeadState.Attacking;

        for (float t = 0f; t < grabWindUp; t += Time.deltaTime)
        {
            FacePlayer();
            yield return null;
        }

        soundTriggerHead.PlaySound(grabSound, volume: 0.3f);

        if (animator) animator.SetTrigger("Grab");

        float end = Time.time + grabHitWindow;
        while (Time.time < end)
        {
            if (TryGrabHit()) break;
            FacePlayer();
            yield return null;
        }
    }

    bool TryGrabHit()
    {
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
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(grabPoint.position, grabRadius);
    }
}

