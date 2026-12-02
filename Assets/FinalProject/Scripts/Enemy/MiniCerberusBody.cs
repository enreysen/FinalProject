using UnityEngine;

public class MiniCerberusBody : MonoBehaviour, IBossDamageable
{
    public MiniCerberusHead head;

    public void Hit(float shieldDamage, float healthDamage)
    {
        if (head == null) return;
        head.Hit(shieldDamage, 0);
    }
}