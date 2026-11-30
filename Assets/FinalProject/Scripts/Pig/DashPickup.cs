using UnityEngine;

public class DashPickup : MonoBehaviour
{
    // TODO: add pickup effect later

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("POWER UP: DASH");

        var dash = other.GetComponentInParent<PigDash>();
        if (dash == null) return;

        dash.Unlock();

        Destroy(gameObject);
    }
}