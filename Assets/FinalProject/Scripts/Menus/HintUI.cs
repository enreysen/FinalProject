using System.Collections;
using TMPro;
using UnityEngine;

public class HintUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText, bodyText;

    Coroutine routine;

    void Awake()
    {
        if (panel) panel.SetActive(false);
    }

    public void Hint(string text, string title = "", float seconds = 6f)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Show(text, title, seconds));
    }

    public void ClearHint()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        if (panel) panel.SetActive(false);
    }

    IEnumerator Show(string text, string title, float seconds)
    {
        if (titleText)
        {
            titleText.text = title;
            titleText.gameObject.SetActive(!string.IsNullOrEmpty(title));
        }
        bodyText.text = text;
        panel.SetActive(true);

        yield return new WaitForSeconds(seconds);

        panel.SetActive(false);
        routine = null;
    }
}