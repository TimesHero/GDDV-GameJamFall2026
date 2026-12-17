using UnityEngine;

public class ReachZoneCondition : WinCondition // player has to touch this zone
{
    bool reached = false; // has the player touched the zone?

    public override bool IsMet()
    {
        return reached;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.GetComponent<PlayerMovement>() != null) // ignores anything that isn't the player
            reached = true;
    }
}
