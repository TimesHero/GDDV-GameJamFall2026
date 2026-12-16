using System.Collections;
using UnityEngine;

public class DeathHandler : MonoBehaviour
{
    Vector3 respawnPosition;
    PlayerMovement playerMovement;
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    [SerializeField] float respawnDelay = 1f;
    [SerializeField] GameManager gameManager;
    [SerializeField] GameObject deathEffect;
    Coroutine respawn = null;

    private void Start()
    {
        playerMovement = gameObject.GetComponent<PlayerMovement>();
        rb = gameObject.GetComponent<Rigidbody2D>();
        spriteRenderer = gameObject.GetComponentInChildren<SpriteRenderer>();
        respawnPosition = transform.position;
    }

    public void Die()
    {
        // If a respawn is already running, the player is already dead
        if (respawn == null)
        {
            // Stop the controls and turn off physics so the player stays put
            playerMovement.FreezeMovement();
            rb.simulated = false;

            // Hide the player and spawn the explosion at the middle of the body
            spriteRenderer.enabled = false;
            if (deathEffect != null)
            {
                Vector3 bodyCentre = transform.position + Vector3.up * 0.6f;
                Instantiate(deathEffect, bodyCentre, Quaternion.identity);
            }

            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlayDeathSound();
            }

            gameManager.ShowDeathText(true);
            respawn = StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);
        gameManager.ShowDeathText(false);

        // Move the player back, then make them visible and solid again
        transform.position = respawnPosition;
        spriteRenderer.enabled = true;
        rb.simulated = true;
        playerMovement.enabled = true;

        respawn = null;

        // Lets other objects, like the bridge, reset themselves
        Events.PlayerRespawn();
    }
}
