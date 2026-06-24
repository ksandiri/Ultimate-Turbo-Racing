using UnityEngine;

public class TrackBoundary : MonoBehaviour
{
    [Header("Boundary Settings")]
    public float maxRadius = 150f;
    public float bounceForce = 0.5f;

    void FixedUpdate()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            // FORCE the calculation to use absolute center (0,0) instead of the object's position
            Vector2 trackCenter = Vector2.zero;

            // Calculate exact distance from center (0,0)
            float carDistance = Vector2.Distance(trackCenter, player.transform.position);

            // If the car tries to cross past the edge of the track lane
            if (carDistance > maxRadius)
            {
                Rigidbody2D carRB = player.GetComponent<Rigidbody2D>();
                if (carRB != null)
                {
                    // Calculate bounce direction pointing straight back toward (0,0)
                    Vector2 bounceDirection = (trackCenter - (Vector2)player.transform.position).normalized;

                    // Deflect the car back
                    carRB.linearVelocity = bounceDirection * bounceForce;

                    Debug.Log("Stay inside the track boundary!");
                }
            }
        }
    }
}