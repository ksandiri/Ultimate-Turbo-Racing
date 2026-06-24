using UnityEngine;
using TMPro;

public class LapTracker : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI lapText; // Your existing display text component

    [Header("Timer Integration")]
    public LapTimer raceTimer; // Drag your Canvas or Timer object here!

    [Header("Lap Configuration")]
    public int totalLaps = 3; // Total laps needed to finish

    private int currentLap = 1;
    private bool passedCheckpoint = false;
    private bool isRaceOver = false;

    void Start()
    {
        if (lapText != null)
        {
            lapText.text = "Lap: " + currentLap + " / " + totalLaps;
        }
    }

    // Call this function when the player car triggers the HalfwayCheckpoint object
    public void PlayerPassedCheckpoint()
    {
        if (isRaceOver) return;
        passedCheckpoint = true;
    }

    // Call this function when the player car triggers the FinishLine object
    public void PlayerPassedFinishLine()
    {
        if (isRaceOver || !passedCheckpoint) return;

        // Reset checkpoint check for the next lap sequence
        passedCheckpoint = false;

        if (currentLap >= totalLaps)
        {
            EndRace();
        }
        else
        {
            currentLap++;
            if (lapText != null)
            {
                lapText.text = "Lap: " + currentLap + " / " + totalLaps;
            }
        }
    }

    void EndRace()
    {
        isRaceOver = true;

        // Update the UI text to declare the race finish
        if (lapText != null)
        {
            lapText.text = "Race\nFinished!\nYou Ended\nIn: 1st";
        }

        // CRUCIAL: Tell the timer to freeze its frame clock!
        if (raceTimer != null)
        {
            raceTimer.StopTimer();
        }
    }
}