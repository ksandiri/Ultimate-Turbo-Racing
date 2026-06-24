using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Car Settings")]
    public float acceleration = 20f;
    public float steering = 200f;
    public float maxSpeed = 12f;
    public float driftFactor = 0.92f;

    private Vector2 moveInput;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Called automatically by the Input System
public void OnMove(InputAction.CallbackContext context)
{
    moveInput = context.ReadValue<Vector2>();
}


void FixedUpdate()
    {
        ApplyEngineForce();
        ApplySteering();
        KillSidewaysVelocity();
    }

    void ApplyEngineForce()
    {
        float accelInput = moveInput.y;

        if (rb.linearVelocity.magnitude > maxSpeed && accelInput > 0)
            return;

        Vector2 force = transform.up * accelInput * acceleration;
        rb.AddForce(force, ForceMode2D.Force);
    }

    void ApplySteering()
    {
        float steerInput = moveInput.x;

        if (rb.linearVelocity.magnitude > 0.2f)
        {
            float direction = Mathf.Sign(Vector2.Dot(rb.linearVelocity, transform.up));
            rb.rotation -= steerInput * steering * direction * Time.fixedDeltaTime;
        }
    }

    void KillSidewaysVelocity()
    {
        Vector2 forward = transform.up * Vector2.Dot(rb.linearVelocity, transform.up);
        Vector2 right = transform.right * Vector2.Dot(rb.linearVelocity, transform.right);

        rb.linearVelocity = forward + right * driftFactor;
    }
}
