using UnityEngine;

public class AICarController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 15f;
    public float rotationSpeed = 200f;

    [Header("Track Settings")]
    public float racingRadius = 55f; // Distance from the center (0,0) the AI will try to stay on

    private Rigidbody2D rb;
    private float currentAngle = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f; // Prevent falling
        }

        // Calculate starting angle based on current position relative to center (0,0)
        currentAngle = Mathf.Atan2(transform.position.y, transform.position.x);
    }

    void FixedUpdate()
    {
        // 1. Progress the angle over time to move around the circle counter-clockwise
        currentAngle -= (speed / racingRadius) * Time.fixedDeltaTime;

        // 2. Calculate the exact target position on the circular track lane
        Vector2 targetPosition = new Vector2(
            Mathf.Cos(currentAngle) * racingRadius,
            Mathf.Sin(currentAngle) * racingRadius
        );

        // 3. Steer towards the target position
        Vector2 directionToTarget = targetPosition - (Vector2)transform.position;
        float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;

        // Smoothly rotate toward the target heading
        float smoothedAngle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(smoothedAngle);

        // 4. Move forward in the direction the AI car is facing
        rb.linearVelocity = transform.up * speed;
    }
}