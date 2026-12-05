using UnityEngine;

public class StompPickup : MonoBehaviour
{
    public CollectUpgrade helper;

    // TODO: add pickup effect later
    void Start()
    {
        if (helper == null) helper = FindAnyObjectByType<CollectUpgrade>();

    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("POWER UP: Stomp");

        var stomp = other.GetComponentInParent<PigStomp>();
        if (stomp == null) return;

        stomp.Unlock();

        helper.LowerPedestal();
        Destroy(gameObject);
    }
}