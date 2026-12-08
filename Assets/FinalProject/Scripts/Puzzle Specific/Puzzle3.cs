using System.Collections;
using UnityEngine;

public class Puzzle3 : MonoBehaviour
{
    public WormSpawner wormSpawner;
    public MiniCerberusSpawner miniSpawner;
    public CollectUpgrade helper;
    public Transform[] spawnPoints;
    public GameObject pedestal;
    public Door door;
    public Gate gate;
    public ShootPickup shootPickup;

    int deadCount = 0;
    bool raisedPedestal = false;

    void Start()
    {
        if (wormSpawner == null) wormSpawner = FindAnyObjectByType<WormSpawner>();
        if (helper == null) helper = FindAnyObjectByType<CollectUpgrade>();
        if (miniSpawner == null) miniSpawner = FindAnyObjectByType<MiniCerberusSpawner>();

        door.unlocked = false;
        gate.Close();

        shootPickup.canCollect = false;
    }

    void Update()
    {
        if (deadCount >= spawnPoints.Length)
        {
            Debug.Log("won puzzle!");
            wormSpawner.StopSpawning();
            door.unlocked = true;
            gate.Open();
            GameProgress.Complete("Puzzle3"); // set the puzzle 3 to complete
        }

        if (wormSpawner.killedStopAmount && !raisedPedestal)
        {
            pedestal.SetActive(true);
            helper.RaisePedestal();
            raisedPedestal = true;
            StartCoroutine(WaitPedestalRaised());

            // continue spawning, but at slower interval
            wormSpawner.spawning = true;
            wormSpawner.killedStopAmount = false;
            wormSpawner.stopAfterTotal = false;
            wormSpawner.maxAlive = 1;
            wormSpawner.spawnInterval = new Vector2(5f, 7f);
        }
    }

    private IEnumerator WaitPedestalRaised()
    {

        yield return new WaitForSeconds(3f);
        shootPickup.canCollect = true;
    }

    public void OnHeadDied()
    {
        deadCount++;

        Debug.Log(deadCount);
    }
}
