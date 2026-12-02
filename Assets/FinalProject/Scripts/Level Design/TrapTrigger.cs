using System.Runtime.InteropServices;
using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    public PigHealth player;
    public CollectUpgrade pedestal;
    public WormSpawner spawner;

    void Start()
    {
        if (player == null) player = FindAnyObjectByType<PigHealth>();
        if (spawner == null) spawner = FindAnyObjectByType<WormSpawner>();
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER ACTIVATED");
        pedestal.LowerPedestal();
        gameObject.SetActive(false);
        spawner.spawning = true;
    }
}