using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public GameObject panel;
    public GameObject promptE;
    public TMP_Text speakerText, bodyText;

    void Awake()
    {
        if (panel) panel.SetActive(false);
        if (promptE) promptE.SetActive(false);
    }

    public void Show(string speaker, string body)
    {
        panel.SetActive(true);
        if (speakerText) speakerText.text = speaker;
        bodyText.text = body;
    }

    public void Hide() => panel.SetActive(false);

    public void SetPrompt(bool on)
    {
        if (promptE) promptE.SetActive(on);
    }
}