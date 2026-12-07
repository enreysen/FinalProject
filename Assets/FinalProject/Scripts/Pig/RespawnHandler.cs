using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RespawnHandler : MonoBehaviour
{
    public PigHealth health;
    public float restartDelay = 2f;
    public CanvasGroup fadeBlack;

    void Start()
    {
        health.onNoHealth.AddListener(() => StartCoroutine(Restart()));
    }

    IEnumerator Restart()
    {
        if (fadeBlack)
        {
            for (float t = 0; t < restartDelay; t += Time.deltaTime) // fade to white
            {
                fadeBlack.alpha = t / restartDelay;
                yield return null;
            }
            fadeBlack.alpha = 1f;
        }

        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
