using UnityEngine;

public class ShootPickup : MonoBehaviour
{
    // TODO: add pickup effect later
    public Transform player;
    public Transform[] spawnPoints;
    public GameObject miniPrefab;
    public CollectUpgrade helper;
    public MiniCerberusSpawner miniSpawner;
    public bool canCollect = false;

    void Start()
    {
        if (miniSpawner == null) miniSpawner = FindAnyObjectByType<MiniCerberusSpawner>();
        if (helper == null) helper = FindAnyObjectByType<CollectUpgrade>();

    }
    void OnTriggerEnter(Collider other)
    {
        if (canCollect)
        {
            Debug.Log("POWER UP: FOOD THROW");

            var shoot = other.GetComponentInParent<PigFoodShoot>();
            if (shoot == null) return;

            shoot.Unlock();

            for (int i = 0; i < spawnPoints.Length; i++)
            {
                miniSpawner.Spawn(spawnPoints[i], miniPrefab, player);
            }
            helper.LowerPedestal();
            Destroy(gameObject);
        }
    }
}