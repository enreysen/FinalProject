using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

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

    [Header("Health Regen")]
    public float regenDelay = 10f;
    public float regenRate = 0.1f;
    private float lastHitTime = -999f;

    private void Awake()
    {
        Current = maxHealth;
    }

    private void Update()
    {
        if (noHealth) return;
        if (Current >= maxHealth) return;
        if (Time.time < lastHitTime + regenDelay) return;

        Current = Mathf.Min(maxHealth, Current + regenRate * Time.deltaTime);
    }
    public void TakeDamage(float amount)
    {
        if (noHealth) return;
        if (Time.time < lastHitTime + invulnerableTime) return;

        lastHitTime = Time.time;
        Current = Mathf.Max(0f, Current - amount);
        onDamaged?.Invoke();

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

        // hault movement
        var controller = GetComponent<StarterAssets.ThirdPersonController>();
        if (controller) controller.enabled = false;

        noHealth = true;
        onNoHealth.Invoke();
    }
}
