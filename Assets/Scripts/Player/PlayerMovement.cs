using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 7f;
    [SerializeField] float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundRadius = 0.2f;
    [SerializeField] LayerMask groundLayer = 1;

    [Header("Player Art")]
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Animator animator;

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    private readonly Collider2D[] hits = new Collider2D[8];
    private static readonly int IsWalking = Animator.StringToHash("IsWalking");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        moveInput = 0;

        if (keyboard == null || Time.timeScale == 0)
        {
            jumpRequested = false;
            return;
        }

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            moveInput -= 1;
        }

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            moveInput += 1;
        }

        bool jumpKey = keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame;

        if (jumpKey || keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }

        if (moveInput != 0)
        {
            spriteRenderer.flipX = moveInput < 0;
        }
    }

    public void FreezeMovement()
    {
        rb.linearVelocity = Vector2.zero;
        animator.SetBool(IsWalking, false);
        this.enabled = false;
    }

    private void FixedUpdate()
    {
        isGrounded = rb.linearVelocity.y <= 0.1f && OnGround();

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput * moveSpeed;

        if (jumpRequested && isGrounded)
        {
            velocity.y = jumpForce;
            isGrounded = false;
        }

        rb.linearVelocity = velocity;
        jumpRequested = false;
        animator.SetBool(IsWalking, isGrounded && moveInput != 0);
    }

    private bool OnGround()
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayer);
        filter.useTriggers = false;

        int count = Physics2D.OverlapCircle(groundCheck.position, groundRadius, filter, hits);

        // The player and platform share a layer. Ignore the player's own colliders.
        for (int i = 0; i < count; i++)
        {
            if (hits[i].attachedRigidbody != rb)
            {
                return true;
            }
        }

        return false;
    }
}
