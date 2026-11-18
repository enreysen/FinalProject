using UnityEngine;

public class PigEat : MonoBehaviour
{
    PigGrowth growth;

    void Awake() 
    {
        growth = GetComponent<PigGrowth>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<FoodItem>(out var food))
        {
            growth.ChangeSize(food.growAmount);
            // TODO: add sound here later
            Debug.Log("Food consumed!");
            Destroy(food.gameObject);
        }
    }
}
