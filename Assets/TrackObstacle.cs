using UnityEngine;

public class TrackObstacle : MonoBehaviour
{
    // This runs when a solid collision happens (Is Trigger is OFF)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.name.Contains("AICar"))
        {
            Debug.Log(collision.gameObject.name + " smashed into a solid barrier!");

            // Optional: You can add an extra physical force push here if you want an extreme bounce
            Rigidbody2D carRB = collision.gameObject.GetComponent<Rigidbody2D>();
            if (carRB != null)
            {
                // Push the car backward from the contact point
                Vector2 bounceDir = collision.contacts[0].normal;
                carRB.AddForce(bounceDir * 15f, ForceMode2D.Impulse);
            }
        }
    }
}