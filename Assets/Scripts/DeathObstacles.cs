using UnityEngine;

public class DeathObstacles : MonoBehaviour // for obstacles that kill the player
{
    public bool isGlowing;
    [SerializeField] GameObject lightParent;

    void OnTriggerEnter2D(Collider2D collider)
    {
       // Debugging Debug.Log($"The collided object is " + collider.gameObject.name); 
       PlayerMovement playerScript = collider.GetComponent<PlayerMovement>(); // get the players script

        if (playerScript != null) //Added for future proofing - Ignores anything that isn't the player.
            playerScript.KillPlayer(); // call the kill player function from it's script
    }

    private void Start()
    {
        lightParent.SetActive(isGlowing);
    }

    public void ToggleGlow(bool val)
    {
        isGlowing = val;
        lightParent.SetActive(isGlowing);
    }
}
