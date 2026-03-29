using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI timerText;

    public float  elapsedTime  { get; private set; }
    public bool   isRunning    { get; private set; }

    public static GameTimer Instance;

    void Awake()
    {
        Instance = this;
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isRunning   = true;
    }

  public void StopTimer()
{
    isRunning = false;
    if (GameUIManager.Instance != null)
        GameUIManager.Instance.ShowSuccess();
}

    void Update()
    {
        if (!isRunning) return;
        elapsedTime += Time.deltaTime;
        if (timerText != null)
            timerText.text = FormatTime(elapsedTime);
    }

    string FormatTime(float t)
    {
        int minutes = (int)(t / 60f);
        int seconds = (int)(t % 60f);
        int millis  = (int)((t * 100f) % 100f);
        return $"{minutes:00}:{seconds:00}.{millis:00}";
    }

}