using UnityEngine;

public class MiniCerberusSpawner : MonoBehaviour
{
    public void Spawn(Transform spawnPoint, GameObject miniHeadPrefab, Transform player) // will be called after collecting foodshoot
    {
        var go = Instantiate(miniHeadPrefab, spawnPoint.position, spawnPoint.rotation);
        var head = go.GetComponent<MiniCerberusHead>();
        if (head != null) head.player = player;
    }
}
