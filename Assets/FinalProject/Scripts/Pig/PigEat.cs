using UnityEngine;

public class PigEat : MonoBehaviour
{
    PigGrowth growth;
    PigHealth health;
    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip eatSound;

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
            soundTrigger.PlaySound(eatSound, startTime: 0.1f);
            Debug.Log("Food consumed!");
            Destroy(food.gameObject);
        }
    }
}
