using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    // Reference to your main lap tracker script
    public LapTracker lapTracker;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (lapTracker != null)
            {
                // Tells the main lap tracker that the player hit the halfway mark!
                lapTracker.PlayerPassedCheckpoint();
            }
        }
    }
}