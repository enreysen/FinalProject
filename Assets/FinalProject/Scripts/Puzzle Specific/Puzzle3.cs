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

    int deadCount = 0;
    bool raisedPedestal = false;

    void Start()
    {
        if (wormSpawner == null) wormSpawner = FindAnyObjectByType<WormSpawner>();
        if (helper == null) helper = FindAnyObjectByType<CollectUpgrade>();
        if (miniSpawner == null) miniSpawner = FindAnyObjectByType<MiniCerberusSpawner>();

        wormSpawner.spawning = false;

        door.unlocked = false;
        gate.Close();
    }

    void Update()
    {
        if (deadCount >= spawnPoints.Length)
        {
            Debug.Log("won puzzle!");
            door.unlocked = true;
            gate.Open();
            GameProgress.Complete("Puzzle3"); // set the puzzle 3 to complete
        }

        if (wormSpawner.killedStopAmount && !raisedPedestal)
        {
            pedestal.SetActive(true);
            helper.RaisePedestal();
            raisedPedestal = true;
        }
    }

    public void OnHeadDied()
    {
        deadCount++;

        Debug.Log(deadCount);
    }
}
