using UnityEngine;

public class PlayerPaddle : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        // Get the Rigidbody2D component attached to this GameObject
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get vertical input (-1 for down, 1 for up, 0 for nothing)
        float verticalInput = Input.GetAxis("Vertical");

        // Create a velocity vector
        Vector2 velocity = new Vector2(0, verticalInput * speed);

        // Apply the velocity to the Rigidbody
        rb.linearVelocity = velocity;
    }
}