using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool Paused { get; private set; }

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject controlsPanel;
    public GameObject DialoguePanel;
    public GameObject HintPanel;

    [Header("Buttons")]
    public Button resumeButton, controlsButton, controlsBackButton, exitButton;

    [Header("Settings")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public Slider brightnessSlider;
    public Image brightnessOverlay;

    [Header("Exit")]
    public string mainMenuScene = "";

    StarterAssets.ThirdPersonController controller;
    StarterAssets.StarterAssetsInputs input;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Paused = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (input) { input.cursorLocked = true; input.cursorInputForLook = true; }

        Time.timeScale = 1f;
        Paused = false;

        var pig = FindAnyObjectByType<PigHealth>();
        if (pig)
        {
            controller = pig.GetComponent<StarterAssets.ThirdPersonController>();
            input = pig.GetComponent<StarterAssets.StarterAssetsInputs>();
        }

        pausePanel.SetActive(false);
        if (controlsPanel) controlsPanel.SetActive(false);

        // buttons
        if (resumeButton) resumeButton.onClick.AddListener(Resume);
        if (controlsButton) controlsButton.onClick.AddListener(() => ShowControls(true));
        if (controlsBackButton) controlsBackButton.onClick.AddListener(() => ShowControls(false));
        if (exitButton) exitButton.onClick.AddListener(ExitGame);

        // sliders
        Setup(volumeSlider, "volume", 1f, SetVolume);
        Setup(sensitivitySlider, "sensitivity", 1f, SetSensitivity);
        Setup(brightnessSlider, "brightness", 1f, SetBrightness);
    }

    void Setup(Slider s, string key, float def, UnityEngine.Events.UnityAction<float> apply)
    {
        float v = PlayerPrefs.GetFloat(key, def);
        if (s)
        {
            s.SetValueWithoutNotify(v);
            s.onValueChanged.AddListener(apply);
        }
        apply(v);
    }

    void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (Paused)
        {
            if (controlsPanel && controlsPanel.activeSelf) ShowControls(false);
            else Resume();
        }
        else Pause();
    }

    public void Pause()
    {
        Paused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        if (DialoguePanel) DialoguePanel.SetActive(false);
        if (HintPanel) HintPanel.SetActive(false);

        if (input)
        {
            input.look = Vector2.zero;
            input.cursorInputForLook = false;
            input.cursorLocked = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        Paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        if (controlsPanel) controlsPanel.SetActive(false);

        if (input)
        {
            input.cursorInputForLook = true;
            input.cursorLocked = true;
        }

        if (DialoguePanel) DialoguePanel.SetActive(true);
        if (HintPanel) HintPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ShowControls(bool show)
    {
        controlsPanel.SetActive(show);
        pausePanel.SetActive(!show);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Paused = false;
        if (!string.IsNullOrEmpty(mainMenuScene))
        {
            SceneManager.LoadScene(mainMenuScene);
            return;
        }
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                        Application.Quit();
#endif
    }

    void SetVolume(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat("volume", v);
    }

    void SetSensitivity(float v)
    {
        if (controller) controller.LookSensitivity = v;
        PlayerPrefs.SetFloat("sensitivity", v);
    }

    void SetBrightness(float v)
    {
        if (brightnessOverlay)
        {
            var c = brightnessOverlay.color;
            c.a = 1f - v;
            brightnessOverlay.color = c;
        }
        PlayerPrefs.SetFloat("brightness", v);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        Paused = false;
    }
}