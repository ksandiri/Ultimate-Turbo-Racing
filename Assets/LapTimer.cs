using UnityEngine;
using TMPro;

public class LapTimer : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI totalTimeText; // Drag your TimerText here

    private float elapsedTime = 0f;
    private bool isRaceFinished = false;

    void Update()
    {
        // Only count up if the race is actively running
        if (!isRaceFinished)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        // Formats the raw time float into a clean 00:00.00 clock layout
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);

        if (totalTimeText != null)
        {
            totalTimeText.text = string.Format("Time: {0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
        }
    }

    // Called remotely by LapTracker when the player hits the final finish line
    public void StopTimer()
    {
        isRaceFinished = true;
        if (totalTimeText != null)
        {
            totalTimeText.color = Color.green; // Turns the clock text green on completion!
        }
    }
}