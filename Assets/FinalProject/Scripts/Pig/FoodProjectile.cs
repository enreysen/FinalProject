using UnityEngine;


public class FoodProjectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 2f;
    public float stunTime = 0.5f;
    public float gravity = 4f;
    public GameObject foodPrefab;
    public LayerMask groundMask;
    // TODO: add hit effect later
    private float fallSpeed;
    public float dropDelay = 0.3f;
    public float laterGravity = 20f;
    private float age;
    Vector3 dir;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip foodMiss;

    [HideInInspector] public float damage;
    [HideInInspector] public float refundAmount;

    void Start()
    {
        dir = transform.forward;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        age += Time.deltaTime;
        float g = age > dropDelay ? laterGravity : gravity; // falls out of sky faster after delay
        fallSpeed += g * Time.deltaTime;
        transform.position += (dir * speed + Vector3.down * fallSpeed) * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (other.GetComponentInParent<PigGrowth>() != null) return;


        var worm = other.GetComponentInParent<WormController>();
        if (worm != null)
        {
            worm.TakeDamage(damage);
            worm.Stun(stunTime);
            Destroy(gameObject);
            return; // enemy hit so no logic for left behind food
        }

        // TODO: add hit effect here later

        var boss = other.GetComponentInParent<CerberusHead>(); // cannot damage body
        if (boss != null)
        {
            boss.Hit(0f, damage * 3.5f); // only damage health, not shield
            Destroy(gameObject);
            return;
        }

        var mini_boss = other.GetComponentInParent<MiniCerberusHead>();
        if (mini_boss != null)
        {
            mini_boss.Hit(0f, damage * 3.5f);
            Destroy(gameObject);
            return;
        }

        // if it doesn't hit an enemy, half can be picked up again
        bool hitGround = (groundMask.value & (1 << other.gameObject.layer)) != 0;
        if (hitGround && foodPrefab && refundAmount > 0f)
        {
            AudioSource.PlayClipAtPoint(foodMiss, transform.position, 1f);
            Debug.Log("plop on ground");

            var food = Instantiate(foodPrefab, transform.position, Quaternion.identity);
            if (food.TryGetComponent<FoodItem>(out var item))
            {
                item.growAmount = refundAmount;
                item.healthAmount = 0;
                item.transform.localScale = new Vector3(transform.localScale.x * 0.5f, transform.localScale.y * 0.5f, transform.localScale.z * 0.5f);
                item.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            }
        }
        Destroy(gameObject);
    }
}
