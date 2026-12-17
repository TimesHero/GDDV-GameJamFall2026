using UnityEngine;

public class Collectible : MonoBehaviour // item the player picks up
{
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.GetComponent<PlayerMovement>() != null) // ignores anything that isn't the player
            gameObject.SetActive(false); // hide it so it counts as collected
    }
}
