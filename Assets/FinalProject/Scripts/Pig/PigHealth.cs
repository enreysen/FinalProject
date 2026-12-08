using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Unity.VisualScripting;

public class PigHealth : MonoBehaviour
{
    [Header("Pig Health Settings")]
    public float maxHealth = 5f;
    public float invulnerableTime = 2f;
    public float Current { get; private set; }
    public float Normalized => Current / maxHealth;
    public bool noHealth { get; private set; }
    private float lastDamaged;
    public UnityEvent onDamaged;
    public UnityEvent onNoHealth;
    public PigDash pigDash;

    [Header("Health Regen")]
    public float regenDelay = 10f;
    public float regenRate = 0.1f;
    private float lastHitTime = -999f;

    [Header("Knockback")]
    public float knockbackDistance = 2f;
    public float knockbackTime = 0.15f;

    [Header("SoundEffects")]
    public SoundTrigger soundTrigger;
    public AudioClip damageTakenSound;
    public AudioClip deathSound;

    private void Awake()
    {
        Current = maxHealth;
        pigDash = GetComponent<PigDash>();
    }

    private void Update()
    {
        if (noHealth) return;
        if (Current >= maxHealth) return;
        if (Time.time < lastHitTime + regenDelay) return;

        Current = Mathf.Min(maxHealth, Current + regenRate * Time.deltaTime);
    }
    public void SetHealth(float health)
    {
        Current = health;
    }
    public void Knockback(Vector3 direction)
    {
        Debug.Log("Knockback");
        StartCoroutine(KnockbackRoutine(direction.normalized));
    }

    IEnumerator KnockbackRoutine(Vector3 direction)
    {
        var cc = GetComponent<CharacterController>();
        Vector3 dir = transform.position - direction;

        dir.y = 0f;
        dir = dir.sqrMagnitude > 0.01f ? dir.normalized : -transform.forward;

        for (float t = 0f; t < knockbackTime; t += Time.deltaTime)
        {
            cc.Move(dir * (knockbackDistance / knockbackTime) * Time.deltaTime);
            yield return null;
        }
    }
    public void TakeDamage(float amount)
    {
        if (noHealth || pigDash.dashing) { Debug.Log("Cannot be harmed: no health/dashing"); return; }
        if (Time.time < lastHitTime + invulnerableTime) return;

        lastHitTime = Time.time;
        Current = Mathf.Max(0f, Current - amount);
        onDamaged?.Invoke();

        soundTrigger.PlaySound(damageTakenSound, startTime: 0f, volume: 0.3f);
        if (Current <= 0f) NoHealth();

        Debug.Log("Damage taken: " + amount);
    }
    public void Heal(float amount)
    {
        if (noHealth) return;
        Current = Mathf.Min(maxHealth, Current + amount);
    }

    private void NoHealth()
    {
        Debug.Log("Out of health!");

        soundTrigger.PlaySound(deathSound);
        // hault movement
        var controller = GetComponent<StarterAssets.ThirdPersonController>();
        if (controller) controller.enabled = false;

        noHealth = true;
        onNoHealth.Invoke();
    }
}
