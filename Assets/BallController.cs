using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 7f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Give the ball an initial push to start the game
        Launch();
    }

    public void Launch()
    {
        // Randomize the initial direction
        float x = Random.Range(0, 2) == 0 ? -1 : 1; // 50/50 chance of left or right
        float y = Random.Range(0, 2) == 0 ? -1 : 1; // 50/50 chance of up or down

        // Apply the force
        rb.linearVelocity = new Vector2(x * speed, y * speed);
    }

    // This is a new method we will use later
    public void ResetBall()
    {
        // Reset position and velocity
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;

        // Relaunch the ball after a short delay
        // Invoke calls a method after a certain time
        Invoke("Launch", 1f);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            // Check which goal was hit based on its X position
            if (transform.position.x > 0) // Ball is on the right side
            {
                // Player scored
                GameManager.instance.PlayerScores();
            }
            else // Ball is on the left side
            {
                // AI scored
                GameManager.instance.AIScores();
            }

            // Reset the ball regardless of who scored
            ResetBall();
        }
    }
}