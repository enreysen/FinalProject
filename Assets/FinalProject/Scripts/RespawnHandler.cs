using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnHandler : MonoBehaviour
{
    public PigHealth health;
    public float restartDelay = 2f;

    void Start()
    {
        health.onNoHealth.AddListener(() => Invoke(nameof(Restart), restartDelay));
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
