using UnityEngine;
using System.Collections;
using JetBrains.Annotations;

public class WormSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject wormPrefab;
    public Transform player;
    public Vector2 spawnInterval = new Vector2(4f, 8f);
    public int maxAlive = 3;
    public float minDistanceFromPlayer = 4f;
    public bool spawning = true;
    int alive;
    public bool ignoreDetectionRange;

    void Start() => StartCoroutine(SpawnLoop());

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            Debug.Log("'here'");
            yield return new WaitForSeconds(Random.Range(spawnInterval.x, spawnInterval.y));
            if (!spawning || alive > maxAlive) continue;
            Debug.Log("random spawn");
            Spawn();
        }
    }

    private void Spawn()
    {
        Transform point = null;
        for (int i = 0; i < 10; i++)
        {
            var p = spawnPoints[Random.Range(0, spawnPoints.Length)];
            point = p;
        }

        if (point == null) { Debug.Log("point is null"); return; }

        var larva = Instantiate(wormPrefab, point.position, point.rotation);
        alive += 1;
        Debug.Log("WORM SPAWNED!");

        var worm = larva.GetComponent<WormController>();
        if (ignoreDetectionRange)
        {
            worm.ignoreDetectionRange = true;
        }

        if (worm != null)
        {
            worm.SetPlayer(player);
            worm.onDeath += () => alive--;
        }
        else
        {
            Destroy(larva, 30f);
            alive--;
        }

    }
    public void StopSpawning() => spawning = false;

}
