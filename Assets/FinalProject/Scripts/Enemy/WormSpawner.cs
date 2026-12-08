using UnityEngine;
using System.Collections;

public class WormSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject wormPrefab;
    public Transform player;
    public Vector2 spawnInterval = new Vector2(4f, 8f);
    public int maxAlive = 3;
    public float minDistanceFromPlayer = 4f;
    public bool spawning = true;
    public bool stopAfterTotal = false;
    public bool killedStopAmount = false;
    public int stopAmount;
    public int alive;
    int killed;
    public bool ignoreDetectionRange;

    void Start() => StartCoroutine(SpawnLoop());

    void Update()
    {
        if (!stopAfterTotal) return;
        if (killed == stopAmount)
        {
            killedStopAmount = true;
            StopSpawning();
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            //Debug.Log("in spawn loop");
            yield return new WaitForSeconds(Random.Range(spawnInterval.x, spawnInterval.y));
            if (!spawning || alive > maxAlive) continue;
            //Debug.Log("random spawn");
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
            worm.onDeath += () => killed++;
        }
        else
        {
            Destroy(larva, 30f);
            alive--;
        }

    }
    public void StopSpawning() => spawning = false;

}
