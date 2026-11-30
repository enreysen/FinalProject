using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class Door : MonoBehaviour
{
    public string sceneName;
    public bool unlocked = true;
    public Transform player;
    public float interactRange = 3f;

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
        if (playerClose() && Keyboard.current.eKey.wasPressedThisFrame && unlocked)
        {
            LoadByName(sceneName);
        }
    }

    public void LoadByName(string name)
    {
        SceneManager.LoadScene(name);
    }

    private bool playerClose()
    {
        return player != null && Vector3.Distance(transform.position, player.position) <= interactRange;
    }

}