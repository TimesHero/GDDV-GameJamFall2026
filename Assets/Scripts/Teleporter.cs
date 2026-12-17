using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField] private Teleporter linkedTeleporter;

    private bool teleportBlocked;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (teleportBlocked || linkedTeleporter == null)
            return;

        linkedTeleporter.teleportBlocked = true;

        Rigidbody2D rb = other.attachedRigidbody;

        if (rb != null)
        {
            rb.position = linkedTeleporter.transform.position;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            other.transform.position = linkedTeleporter.transform.position;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            teleportBlocked = false;
    }
}