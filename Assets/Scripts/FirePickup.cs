
using UnityEngine;

public class FirePickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object touching the coin is the player
        if (collision.CompareTag("Player"))
        {
            AudioM.instance.PowerUpSound2();
            // Find the CoinManager and increase the coin count
            FindFirstObjectByType<CoinManager>().AddCoin();

            // Destroy the collected coin
            Destroy(gameObject);
        }
    }
}
