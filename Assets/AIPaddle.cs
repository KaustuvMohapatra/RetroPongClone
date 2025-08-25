using UnityEngine;

public class AIPaddle : MonoBehaviour
{
    public Transform ball; 
    public float deadZone = 0.5f; // The size of the tolerance area

    private Rigidbody2D rb;
    private float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = GameManager.instance.aiSpeed;
    }

    void FixedUpdate() // It's better to move Rigidbodies in FixedUpdate
    {
        // If the ball is on the AI's side of the court
        if (ball.position.x > 0)
        {
            // If the ball is above the paddle AND outside the dead zone
            if (ball.position.y > transform.position.y + deadZone)
            {
                rb.linearVelocity = new Vector2(0, speed);
            }
            // Else if the ball is below the paddle AND outside the dead zone
            else if (ball.position.y < transform.position.y - deadZone)
            {
                rb.linearVelocity = new Vector2(0, -speed);
            }
            // Otherwise, the ball is inside the dead zone, so stop moving.
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
        else // If the ball is on the player's side, move back to center
        {
            // This part can remain the same
            if (transform.position.y > 0.1f)
            {
                rb.linearVelocity = new Vector2(0, -speed / 2);
            }
            else if (transform.position.y < -0.1f)
            {
                rb.linearVelocity = new Vector2(0, speed / 2);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}