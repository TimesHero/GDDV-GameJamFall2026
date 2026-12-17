
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    // Movement settings
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float jumpCutMulti = 0.4f;

    // The Y position where the player gonna die
    public float deathHeight = -10f;

    // The position where the player respawns
    private Vector2 respawnPosition;

    // References and player states
    public Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    
    private bool isDead;
    static public UnityEvent event_playerResets = new UnityEvent(); //event that plays when player respawn, twist use it to reset.
    // below event is also used by the goal object to stop objects from killing the player when they win
    static public UnityEvent event_playerDies = new UnityEvent(); //event that plays when player dies, twist use it to reset


    [Header("Ground Detection")]
    [SerializeField] private Collider2D playerCollider;
    [SerializeField] private float groundCheckDistance = 0.05f;

    [SerializeField] Animator animator;

    void Start()
    {
        respawnPosition = gameObject.transform.position;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; //disables input while paused

        CheckGrounded();
        // Read horizontal input from A/D or arrow keys
        moveInput = Input.GetAxisRaw("Horizontal");
        
        // Apply horizontal movement using physics
        if (!isDead)
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }

        if (moveInput != 0 && isGrounded && !isDead)
        {
            AudioM.instance.RunningSound();
        }

        // Jump when Space is pressed and the player is on the ground
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
            && isGrounded && !isDead)
        {
            AudioM.instance.JumpSound();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        // Cut jump short when the button is released
        if ((Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.Space))
            && rb.linearVelocityY > 0f && !isDead)
        {
            rb.linearVelocityY *= jumpCutMulti;
        }

        // Check if the player has fallen below the death height
        if (transform.position.y < deathHeight && !isDead)
        {
            Die();
        }

        HandleAnimations();
        
    }

    public void Die()
    {
        if(isDead) return;
        // Prevent the player from dying multiple times
        isDead = true;
         // for objects that need this to trigger a function
        // Increase the death counter very important you can replace anything but keep the counter
        //Technically I'm not replacing it I'm just making it work a little better...
        // i did not touch the code but I wanted to comment :3
        Events.PlayerDied();

        // Stop the player's movement
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;


        event_playerDies.Invoke();
        StartCoroutine(Respawn());
    }

    private void HandleAnimations()
    {
        if(moveInput != 0)
        {
            gameObject.transform.localScale = new Vector3(moveInput, 1, 1);
            animator.SetBool("isWalking", true);
        }
        else animator.SetBool("isWalking", false);

        animator.SetBool("isGrounded", isGrounded);

        animator.SetFloat("yVelocity", rb.linearVelocityY);

        animator.SetBool("isDead", isDead);
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(0.5f);
        rb.bodyType = RigidbodyType2D.Dynamic;
        gameObject.transform.position = respawnPosition;
        isDead = false;
        yield return new WaitForSeconds(0.1f);
        event_playerResets.Invoke();
    }

    private void CheckGrounded()
    {
        Bounds bounds = playerCollider.bounds;

        Vector2 checkPosition = new Vector2(
            bounds.center.x,
            bounds.min.y - groundCheckDistance / 2f
        );

        Vector2 checkSize = new Vector2(
            bounds.size.x * 0.8f,
            groundCheckDistance
        );

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            checkPosition, checkSize, 0f
        );

        isGrounded = false;

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Ground") &&
                !hit.isTrigger &&
                rb.linearVelocityY <= 0.01f)
            {
                isGrounded = true;
                break;
            }
        }
    }
}