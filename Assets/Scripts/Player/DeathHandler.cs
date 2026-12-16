using System.Collections;
using UnityEngine;

public class DeathHandler : MonoBehaviour
{
    Vector3 respawnPosition;
    PlayerMovement playerMovement;
    [SerializeField] float respawnDelay;
    [SerializeField] GameManager gameManager;
    Coroutine respawn = null;

    private void Start()
    {
        playerMovement = gameObject.GetComponent<PlayerMovement>();
        respawnPosition = transform.position;
    }

    public void Die()
    {
        if (respawn == null)
        {
            gameManager.ShowDeathText(true);
            respawn = StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);
        gameManager.ShowDeathText(false);
        transform.position = respawnPosition;
        playerMovement.enabled = true;
        respawn = null;
        Events.PlayerRespawn();
    }
}
