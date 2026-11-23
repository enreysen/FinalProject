using System;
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
    public UnityEvent onDamaged;
    public UnityEvent onNoHealth;

    float lastHitTime = float.MinValue;

    void Awake()
    {
        Current = maxHealth;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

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
