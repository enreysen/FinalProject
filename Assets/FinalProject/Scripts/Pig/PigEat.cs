using UnityEngine;

public class PigEat : MonoBehaviour
{
    PigGrowth growth;
    PigHealth health;

    void Awake()
    {
        growth = GetComponent<PigGrowth>();
        health = GetComponent<PigHealth>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<FoodItem>(out var food))
        {
            growth.ChangeSize(food.growAmount);
            health.Heal(food.healthAmount);
            // TODO: add sound here later
            Debug.Log("Food consumed!");
            Destroy(food.gameObject);
        }
    }
}
