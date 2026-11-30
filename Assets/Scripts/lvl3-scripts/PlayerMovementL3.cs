using UnityEngine;

public class PlayerMovementL3 : MonoBehaviour 
{ 
    // Speed at which the player moves (adjustable in the Inspector)
    [SerializeField] private float speed = 5f; 
    [SerializeField] private float jumpForce = 8f;

    // Reference to the Rigidbody2D component used for physics-based movement
    private Rigidbody2D body;

    // Store the original scale to prevent it from resetting
    private Vector3 originalScale;

    private Animator anim;

    private bool grounded;
    private void Awake() 
    { 
        // Get and store the Rigidbody2D component attached to the player GameObject
        body = GetComponent<Rigidbody2D>(); 
        anim = GetComponent<Animator>();

        // Store the original scale of the GameObject
        originalScale = transform.localScale;
    } 
 
    private void Update() 
    { 
        float horizontalInput = Input.GetAxis("Horizontal");

        // Apply horizontal movement
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);

        // Flip sprite based on direction, while keeping original scale
        if (horizontalInput > 0.01f)
        {
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
        else if (horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        }
       
        if (Input.GetKey(KeyCode.Space) && grounded) 
        {
            Jump();
        }
        
        //for the animation run
        
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("ground", grounded);
    }

    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        grounded = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            grounded = true;
        }
    }
}