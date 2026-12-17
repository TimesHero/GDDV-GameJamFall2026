
using UnityEngine;

public class CoinDamage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object touching the fire is the player
        if (collision.CompareTag("Player"))
        {
            // Get the player's movement script
            PlayerMovement player = collision.GetComponent<PlayerMovement>();

            // Kill the player if the script exists
            if (player != null)
            {
                player.Die();
            }
        }
    }
}
