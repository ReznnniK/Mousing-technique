using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI timerText;

    private float timeRemainig;
    private bool isRunning;

    public event Action OnTimerFinished;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        bool flowControl = UpdateTimer();
        if (!flowControl)
        {
            return;
        }
    }

    private bool UpdateTimer()
    {
        if (!isRunning) return false;
        timeRemainig -= Time.deltaTime;
        timeRemainig = Mathf.Max(0f, timeRemainig);

        UpdateTimerText();
        if (timeRemainig <= 0f)
        {
            isRunning = false;
            OnTimerFinished.Invoke();
        }
        return true;
    }

    public void StartTimer(float duration = 10f)
    {
        timeRemainig = duration;
        isRunning = true;
    }
    public void UpdateTimerText()
    {
        if (timeRemainig > 0f)
        {
            int totalSeconds = Mathf.CeilToInt(timeRemainig);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            timerText.text = $"Time Left: {(minutes > 9 ? minutes.ToString() : "0" + minutes)}:{(seconds > 9 ? seconds.ToString() : "0" + seconds)}";
        }
        else
        {
            timerText.text = "Time Left: 00:00";
        }
    }
    public void stopTimer()
    {
        isRunning = false;
        timeRemainig = 0f;
        UpdateTimerText();
    }
}
