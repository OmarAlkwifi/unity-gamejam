using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject successPanel;

void Update()
{
    if (startPanel.activeSelf && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return)))
    {
        StartGame();
    }
}

    void Awake()
    {
        Instance = this;
        gameOverPanel.SetActive(false);
        successPanel.SetActive(false);
        startPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;
        if (GameTimer.Instance != null)
            GameTimer.Instance.StartTimer();
    }

    public void ShowGameOver() => gameOverPanel.SetActive(true);
    public void ShowSuccess()  => successPanel.SetActive(true);
}