using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Size Bounds")]
    [SerializeField] float minSize;
    [SerializeField] float maxSize;
    [Header("Decay Values")]
    [SerializeField] float decayRate;
    [SerializeField] float deathThreshold;
    [SerializeField] float deathDelay;
    [SerializeField] float jumpDecay;

    [SerializeField] float jumpSpeed;
    bool grounded = false;
    [SerializeField] Transform groundCheckLoc;
    Vector2 groundCheckDimensions = new Vector2(0.55f, 0.01f);
    Coroutine deathCountdown;
    Rigidbody2D myRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.localScale.x > minSize)
        {
            gameObject.transform.localScale -= decayRate * Time.deltaTime * Vector3.one;
        }
        if (gameObject.transform.localScale.x <= deathThreshold && deathCountdown == null)
        {
            deathCountdown = StartCoroutine(DeathTimer());
        }
        else if (gameObject.transform.localScale.x > deathThreshold && deathCountdown != null)
        {
            StopCoroutine(deathCountdown);
            deathCountdown = null;
        }
        grounded = Physics2D.OverlapBox(groundCheckLoc.position, groundCheckDimensions, LayerMask.GetMask("Ground"));
    }

    IEnumerator DeathTimer()
    {
        float deathClock = deathDelay;
        while (deathClock > 0)
        {
            deathClock -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        Die();
    }

    void Die()
    {
        Debug.Log("The Player has died");
    }

    void OnJump()
    {
        if (grounded)
        {
            myRb.linearVelocityY = 0;
            myRb.AddForceY(jumpSpeed, ForceMode2D.Impulse);
            transform.localScale -= jumpDecay * Vector3.one;
            if (transform.localScale.x < minSize)
            {
                transform.localScale = Vector3.one * minSize;
            }
        }
    }

    public void Eat(float value)
    {
        transform.localScale += Vector3.one * value;
        if (transform.localScale.x > maxSize)
        {
            transform.localScale = Vector3.one * maxSize;
        }
    }
}
