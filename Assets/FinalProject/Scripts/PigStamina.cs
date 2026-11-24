using UnityEngine;

public class PigStamina : MonoBehaviour
{
    public float maxStamina = 100f;
    public float regenRate = 15f;
    public float regenDelay = 1f;

    public float Current { get; private set; }

    public float Normalized => Current / maxStamina;

    float lastSpendTime = float.MinValue;

    void Awake() => Current = maxStamina;

    void Update()
    {
        if (Current >= maxStamina) return;
        if (Time.time < lastSpendTime + regenDelay) return;

        Current = Mathf.Min(maxStamina, Current + regenRate * Time.deltaTime);
        //Debug.Log("Stamina: " + Current);
    }

    public bool CanAfford(float cost) => Current >= cost;

    public bool TrySpend(float cost)
    {
        if (Current < cost) return false;
        Current -= cost;
        lastSpendTime = Time.time;
        return true;
    }
}
