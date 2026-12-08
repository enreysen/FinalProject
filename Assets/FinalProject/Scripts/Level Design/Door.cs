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
    public GameObject hintOpen;
    public GameObject hintLocked;
    public string puzzleId;
    public GameObject hintCompleted;
    bool completed;
    bool showCompleted;
    public bool isBoss;

    void Start()
    {
        if (player == null)
        {
            var pig = FindAnyObjectByType<PigHealth>();
            if (pig) player = pig.transform;
        }

        if (!isBoss && GameProgress.IsDone(puzzleId))
        {
            completed = true;
            unlocked = false;
        }
    }
    bool showOpen, showLocked;

    private void Update()
    {
        if (isBoss) unlocked = GameProgress.Dash && GameProgress.Stomp && GameProgress.FoodShoot;

        bool active = playerClose() && PlayerFacing();

        SetHint(hintOpen, active && unlocked, ref showOpen);
        SetHint(hintLocked, active && !unlocked && !completed, ref showLocked);
        SetHint(hintCompleted, active && completed, ref showCompleted);

        if (active && unlocked && Keyboard.current.eKey.wasPressedThisFrame) LoadByName(sceneName);
    }

    void SetHint(GameObject hint, bool want, ref bool shown)
    {
        if (want == shown) return;
        shown = want;
        hint.SetActive(want);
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