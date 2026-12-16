using UnityEngine;

public class DeathObstacles : MonoBehaviour // for obstacles that kill the player
{
    void OnTriggerEnter2D(Collider2D collider)
    {
       // Debugging Debug.Log($"The collided object is " + collider.gameObject.name); 
       PlayerMovement playerScript = (PlayerMovement) collider.gameObject.GetComponent(typeof(PlayerMovement)); // get the players script
       playerScript.KillPlayer(); // call the kill player function from it's script
    }
}
