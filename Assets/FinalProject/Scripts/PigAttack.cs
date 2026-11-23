using UnityEngine;
using UnityEngine.InputSystem;

public class PigAttack : MonoBehaviour
{
    public Transform attackPoint; // empty child at the snout
    public float attackRadius = 0.8f; // radius at size 1
    public LayerMask enemyLayer;
    public float baseDamage = 1f;
    public float cooldown = 1f;

    PigGrowth growth;
    float nextAttackTime;

    void Awake() => growth = GetComponent<PigGrowth>();

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldown;
            Attack();
        }
    }

    void Attack()
    {
        Debug.Log("attack!");
        float r = attackRadius * growth.Size;
        float damage = baseDamage * Mathf.Lerp(0.7f, 1.5f, growth.Normalized); // bigger pig, more damage

        foreach (var hit in Physics.OverlapSphere(attackPoint.position, r, enemyLayer))
        {
            var worm = hit.GetComponentInParent<WormController>();
            if (worm != null) worm.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        float s = growth ? growth.Size : 1f;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius * s);
    }
}