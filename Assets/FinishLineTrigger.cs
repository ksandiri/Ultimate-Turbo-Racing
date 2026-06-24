using UnityEngine;

public class FinishLineTrigger : MonoBehaviour
{
    // Reference to your main lap tracker script
    public LapTracker lapTracker;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (lapTracker != null)
            {
                // Tells the main lap tracker that the player crossed the finish line!
                lapTracker.PlayerPassedFinishLine();
            }
            else
            {
                Debug.LogWarning("Please drag the HalfwayCheckpoint object into the lapTracker slot!");
            }
        }
    }
}