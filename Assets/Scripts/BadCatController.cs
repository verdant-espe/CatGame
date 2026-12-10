using UnityEngine;

public class BadCatController : MonoBehaviour
{
    // Controls forward and backward movement
    private float forwardInput;

    // Controls left and right movement
    private float horizontalInput;

    // Controls player speed
    private float moveSpeed = 2.0f;

    // Controls player jump
    private Vector3 jump;

    // Controls player jump force
    private float jumpForce = 6.0f;

    // Tells whether or not player is grounded
    private bool isGrounded;

    // References Rigidbody
    private Rigidbody rb;

    // References camera focal point
    private GameObject focalPoint;

    // References sprite renderer
    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Gets component for RigidBody
        rb = GetComponent<Rigidbody>();

        // Finds focal point game object
        focalPoint = GameObject.Find("FocalPoint");

        // Assigns spriteRenderer to sprite renderer component
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Jump height
        jump = new Vector3(0.0f, 2.5f, 0.0f);
        
    }

    /// Creates a red line from the player's position that faces right
    public void OnDrawGizmos()
    {
        //// Sets Gizmo color to red
        Gizmos.color = Color.red;
        //// Draws a line to the right
        Gizmos.DrawLine(transform.position, transform.right * 500f);
    }

    // Update is called once per frame
    void Update()
    {
        // Sets the input for vertical movement
        forwardInput = Input.GetAxis("Vertical");

        // Sets the input for horizontal movement
        horizontalInput = Input.GetAxis("Horizontal");

        // Checks if player is flipped the correct way, facing right when moving right, facing left when moving left
        if(horizontalInput < -.1f)
        {
            spriteRenderer.flipX = true;
        }

        if(horizontalInput > .1f)
        {
            spriteRenderer.flipX = false;
        }

            // Moves the player forwards and backwards
            transform.Translate(focalPoint.transform.forward * Time.deltaTime * moveSpeed * forwardInput);

        // Moves the player left and right
        transform.Translate(focalPoint.transform.right * Time.deltaTime * moveSpeed * horizontalInput );

        // Lets player jump
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Uses force to bring down player after jump
            rb.AddForce(jump * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Player is touching ground
    void OnCollisionStay()
    {
        isGrounded = true;
    }
}
