using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using Mono.Cecil.Cil;
using StarterAssets;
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
    ThirdPersonController controller;

    [Header("Sound Effects")]
    public SoundTrigger soundTrigger;
    public AudioClip doorLockedSound;
    public AudioClip exitDoorSound;

    void Start()
    {
        if (player == null)
        {
            var pig = FindAnyObjectByType<PigHealth>();
            if (pig) player = pig.transform;
        }

        if (controller == null)
        {
            controller = FindAnyObjectByType<ThirdPersonController>();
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

        if (active && unlocked && Keyboard.current.eKey.wasPressedThisFrame) { soundTrigger.PlaySound(exitDoorSound, volume: 0.6f); StartCoroutine(LoadByName(sceneName)); }
        else if (active && !unlocked && Keyboard.current.eKey.wasPressedThisFrame) soundTrigger.PlaySound(doorLockedSound, volume: 0.3f);
    }

    void SetHint(GameObject hint, bool want, ref bool shown)
    {
        if (want == shown) return;
        shown = want;
        hint.SetActive(want);
    }

    IEnumerator LoadByName(string name)
    {
        controller.MovementLocked = true;
        yield return new WaitForSeconds(1.2f);
        controller.MovementLocked = false;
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