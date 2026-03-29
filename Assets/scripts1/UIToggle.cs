using UnityEngine;

public class UIToggle : MonoBehaviour
{
    public GameObject panel;

    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
    }

    void Start()
    {
        panel.SetActive(false);
    }
}