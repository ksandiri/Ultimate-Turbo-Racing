using UnityEngine;

public class CarRaceProgress : MonoBehaviour
{
    [HideInInspector] public int checkpointsPassed = 0;
    [HideInInspector] public float distanceToNextCheckpoint = 0f;

    // This helps the placement tracker identify if this script belongs to the human player
    public bool isPlayer = false;

    private Transform nextCheckpointTarget;

    void Start()
    {
        // Find the first checkpoint to start measuring distance
        FindNextCheckpoint();
    }

    void Update()
    {
        if (nextCheckpointTarget != null)
        {
            // Measure how close the car is to its next target line
            distanceToNextCheckpoint = Vector2.Distance(transform.position, nextCheckpointTarget.position);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Checks for your checkpoints by their exact object names instead of tags
        if (other.name == "FinishLine" || other.name == "HalfwayCheckpoint" || other.name == "Checkpoint")
        {
            checkpointsPassed++;

            // Update what the next target checkpoint is
            FindNextCheckpoint();
        }
    }

    void FindNextCheckpoint()
    {
        // Alternates target tracking between your two main track gates
        if (checkpointsPassed % 2 == 0)
        {
            GameObject obj = GameObject.Find("HalfwayCheckpoint");
            if (obj != null) nextCheckpointTarget = obj.transform;
        }
        else
        {
            GameObject obj = GameObject.Find("FinishLine");
            if (obj != null) nextCheckpointTarget = obj.transform;
        }
    }
}