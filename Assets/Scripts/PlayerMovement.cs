using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Rigidbody2D RB;
    [SerializeField] Transform groundCheck;
    [SerializeField] BoxCollider2D boxCollider2D;
    [SerializeField] Transform sprites;
    [SerializeField] Animator animator;

    [Header("Movement Settings")]
    [SerializeField] float moveSpeed;
    [SerializeField] float acceleration;
    [SerializeField] float jumpSpeed;

    [Header("Particle Effects")]
    [SerializeField] ParticleSystem walkParticles;
    [SerializeField] ParticleSystem doubleJumpParticles;


    [Header("Extra")]
    [SerializeField] Canvas deathPopupCanvas; // this is the canvas that holds the popup that shows on death

    private bool grounded = false;
    float groundCheckRadius = 0.02f;
    bool didDoubleJump = false;

    void Update()
    {
        if (Time.timeScale == 0f) return; //skips input when menus open to prevent jumping while "paused"

        if(animator.GetBool("isDead") != true){ // if player is not dead
            float xVelocity = Mathf.MoveTowards(RB.linearVelocityX, InputManager.instance.moveInput.x * moveSpeed, acceleration * Time.deltaTime);
            RB.linearVelocity = new Vector2(xVelocity, RB.linearVelocityY);

            if(InputManager.instance.moveInput.x != 0) animator.SetBool("IsWalking", true);
            else animator.SetBool("IsWalking", false);

            grounded = Physics2D.OverlapBox(groundCheck.position, new Vector2(boxCollider2D.size.x,groundCheckRadius),0, LayerMask.GetMask("Ground"));
            animator.SetBool("Grounded", grounded);
            if (grounded)
            {
                didDoubleJump = false;
            }

            if (InputManager.instance.jumpInput)
            {
                if (grounded)
                {
                    Jump();
                    if (AudioM.instance != null)
                        AudioM.instance.FirstJump();
                }
                else if (!didDoubleJump)
                {
                    didDoubleJump = true;
                    Jump();
                    if (doubleJumpParticles != null)
                        doubleJumpParticles.Play();

                    if (AudioM.instance != null) //makes sure AudioM isn't missing
                        AudioM.instance.SecondJump(); //play double jump sound
                }
            }
            HandleTurning(); // visual for player sprite flipping
            animator.SetFloat("YVelocity", RB.linearVelocityY);

            if (grounded && InputManager.instance.moveInput.x != 0 && AudioM.instance != null)
                AudioM.instance.RunningSound();

            HandleWalkParticles();
        }
    }

    public void Jump()
    {
        RB.linearVelocityY = 0;
        RB.AddForceY(jumpSpeed, ForceMode2D.Impulse);
    }

    private void HandleTurning()
    {
        if(InputManager.instance.moveInput.x > 0)
        {
            sprites.localScale = new Vector2(-1, 1);
        }
        else if(InputManager.instance.moveInput.x < 0)
        {
            sprites.localScale = new Vector2(1, 1);
        }
    }

    private void HandleWalkParticles()
    {
        if (walkParticles == null)
            return;

        bool isWalking = InputManager.instance.moveInput.x != 0;

        if (isWalking && grounded)
        {
            if (!walkParticles.isPlaying)
                walkParticles.Play();
        }
        else
        {
            if (walkParticles.isPlaying)
                walkParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawCube(groundCheck.position, new Vector2(boxCollider2D.size.x, groundCheckRadius));
    }


    public bool IsDead() // lets other scripts check if the player is dead
    {
        return animator.GetBool("isDead");
    }

    public void KillPlayer() // when player touches somthing that would kill it
    {
        animator.SetBool("isDead", true); // this is to make the dead state
        doubleJumpParticles.Play();
        DeathPopupHandler deathPopupScript = (DeathPopupHandler) deathPopupCanvas.GetComponent(typeof(DeathPopupHandler)); // get the script on the death popup canvas to show the popups
        deathPopupScript.showDeathPopup(); // show the death popup
    }
}
