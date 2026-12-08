using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [Header("Scenes")]
    public string TutorialScene;

    [Header("Buttons")]
    public Button startButton, exitButton;

    void Start()
    {
        // buttons
        if (startButton) startButton.onClick.AddListener(StartGame);
        if (exitButton) exitButton.onClick.AddListener(ExitGame);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    void StartGame()
    {
        SceneManager.LoadScene(TutorialScene);
    }

    void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                        Application.Quit();
#endif
    }
}
