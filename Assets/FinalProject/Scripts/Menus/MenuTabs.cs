using UnityEngine;
using UnityEngine.UI;

public class MenuTabs : MonoBehaviour
{
    public GameObject[] panels;
    public Image[] tabImages;
    public Color selected = new Color(1f, 0.62f, 0.1f);
    public Color normal = new Color(0.35f, 0.17f, 0.06f);

    void OnEnable() => ShowTab(0);

    public void ShowTab(int index)
    {
        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].SetActive(i == index);
            if (i < tabImages.Length) tabImages[i].color = i == index ? selected : normal;
        }
    }
}