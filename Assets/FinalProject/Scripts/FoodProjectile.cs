using Unity.VisualScripting;
using UnityEngine;

public class FoodProjectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 2f;
    public float stunTime = 0.5f;
    public GameObject foodPrefab;
    // TODO: add hit effect later

    [HideInInspector] public float damage;
    [HideInInspector] public float refundAmount;

    void Start() => Destroy(gameObject, lifetime);

    void Update() => transform.position += transform.forward * speed * Time.deltaTime;

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<PigGrowth>() != null) return;

        var worm = other.GetComponentInParent<WormController>();
        if (worm != null)
        {
            Debug.Log("Worm hit!");
            worm.TakeDamage(damage);
            worm.Stun(stunTime);
            Destroy(gameObject);
        }

        // TODO: add hit effect here later

        if (foodPrefab && refundAmount > 0f)
        {
            var food = Instantiate(foodPrefab, transform.position, Quaternion.identity);
            if (food.TryGetComponent<FoodItem>(out var item)) item.growAmount = refundAmount;
        }

        Destroy(gameObject);
    }
}
