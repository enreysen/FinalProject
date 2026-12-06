using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using StarterAssets;

public class Portal : MonoBehaviour
{
    public bool active = false;
    public string sceneName;
    public Transform player;
    public GameObject hint;
    public ThirdPersonController controller;

    [Header("Fade Out")]
    public CanvasGroup fadeWhite;
    public float interactRange = 3f;
    public float fadeTime = 3f;
    public float holdTime = 3f;
    bool finishing;

    void Update()
    {
        if (finishing) return;

        bool show = active && playerClose();
        hint.SetActive(show);

        if (show && Keyboard.current.eKey.wasPressedThisFrame)
        {
            hint.SetActive(false);
            StartCoroutine(FinishGame());
        }
    }

    private bool playerClose()
    {
        return player != null && Vector3.Distance(transform.position, player.position) <= interactRange;
    }

    IEnumerator FinishGame()
    {
        finishing = true;
        controller.MovementLocked = true;

        for (float t = 0; t < fadeTime; t += Time.deltaTime) // fade to white
        {
            fadeWhite.alpha = t / fadeTime;
            yield return null;
        }
        fadeWhite.alpha = 1f;

        yield return new WaitForSeconds(holdTime);
        SceneManager.LoadScene(sceneName);
    }
}
