using UnityEngine;

public class FirePatch : MonoBehaviour
{
    public float lifetime = 10f;
    public float damage = 1f;
    public float tickInterval = 0.5f;
    public bool forever = false;

    float nextTick;

    void Start()
    {
        if (!forever) Destroy(gameObject, lifetime);
    }

    void OnTriggerStay(Collider other)
    {
        if (Time.time < nextTick) return;

        var health = other.GetComponentInParent<PigHealth>();
        if (health == null) return;

        health.TakeDamage(damage);
        nextTick = Time.time + tickInterval;
    }
}