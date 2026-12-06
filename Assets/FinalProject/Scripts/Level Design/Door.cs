using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class Door : MonoBehaviour
{
    public string sceneName;
    public bool unlocked = true;
    public Transform player;
    public float interactRange = 3f;
    public float facingThreshold = 0.5f;
    public string returnSpawnId;

    void Start()
    {
        if (player == null)
        {
            var pig = FindAnyObjectByType<PigHealth>();
            if (pig) player = pig.transform;
        }
    }
    private void Update()
    {
        if (playerClose() && Keyboard.current.eKey.wasPressedThisFrame && unlocked && PlayerFacing())
        {
            LoadByName(sceneName);
        }
    }

    public void LoadByName(string name)
    {
        player.GetComponent<PlayerProgress>().SaveProgress(); // save current health, size, etc.
        GameProgress.SpawnId = returnSpawnId;
        SceneManager.LoadScene(name);
    }

    private bool playerClose()
    {
        return player != null && Vector3.Distance(transform.position, player.position) <= interactRange;
    }

    bool PlayerFacing()
    {
        Vector3 toDoor = transform.position - player.position;
        toDoor.y = 0;
        return Vector3.Dot(player.forward, toDoor.normalized) > facingThreshold;
    }

}