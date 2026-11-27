using UnityEngine;

public class CerberusBody : MonoBehaviour, IBossDamageable
{
    public CerberusHead head;
    public float bodyDamageMultiplier = 0.6f;

    public void Hit(float shieldDamage, float healthDamage)
    {
        if (head == null) return;
        head.Hit(shieldDamage * bodyDamageMultiplier, 0); // only damage worm if attacking head
    }
}