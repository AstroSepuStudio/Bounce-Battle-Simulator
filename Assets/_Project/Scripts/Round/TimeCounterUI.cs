using System;
using TMPro;
using UnityEngine;

public enum TimeCounterMode { CountUp, CountDown }

public class TimeCounterUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TimeCounterMode mode = TimeCounterMode.CountUp;
    [SerializeField] float startingTime = 0f;
    [SerializeField] bool autoStart = true;
    [SerializeField] bool useUnscaledTime = false;

    float currentTime;
    bool isRunning;

    public event Action OnCountdownComplete;

    public float CurrentTime => currentTime;
    public bool IsRunning => isRunning;

    void Awake()
    {
        currentTime = startingTime;
        UpdateDisplay();
    }

    void Start()
    {
        if (autoStart)
            StartCounter();
    }

    void Update()
    {
        if (!isRunning)
            return;

        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        currentTime += mode == TimeCounterMode.CountUp ? delta : -delta;

        if (mode == TimeCounterMode.CountDown && currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;
            UpdateDisplay();
            OnCountdownComplete?.Invoke();
            return;
        }

        UpdateDisplay();
    }

    public void StartCounter() => isRunning = true;
    public void Pause() => isRunning = false;

    public void ResetCounter(float? newStartingTime = null)
    {
        currentTime = newStartingTime ?? startingTime;
        UpdateDisplay();
    }

    public void SetTime(float time)
    {
        currentTime = Mathf.Max(0f, time);
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (timeText == null)
            return;

        float clamped = Mathf.Max(0f, currentTime);
        int minutes = Mathf.FloorToInt(clamped / 60f);
        int seconds = Mathf.FloorToInt(clamped % 60f);
        timeText.text = $"{minutes:00}:{seconds:00}";
    }
}
