using UnityEngine;

public class StompPickup : MonoBehaviour
{
    // TODO: add pickup effect later

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("POWER UP: Stomp");

        var stomp = other.GetComponentInParent<PigStomp>();
        if (stomp == null) return;

        stomp.Unlock();

        Destroy(gameObject);
    }
}