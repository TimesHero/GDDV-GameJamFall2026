using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] float reloadDelay = 1f;
    private bool isDead;

    public void Die()
    {
        // Stops two hazards from killing the player at the same time
        if (isDead) return;
        isDead = true;

        // Stop the controls and hold the goblin in place
        GetComponent<PlayerMovement>().FreezeMovement();
        GetComponent<Rigidbody2D>().simulated = false;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayDeathSound();
        }

        // Wait a moment so the player sees what killed them
        Invoke(nameof(ReloadLevel), reloadDelay);
    }

    private void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}