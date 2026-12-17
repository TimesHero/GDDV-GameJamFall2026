using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel; // the panel that shows when paused

    private void Start()
    {
        pausePanel.SetActive(false); // hide it
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // press esc to pause or unpause
        {
            if (pausePanel.activeSelf) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f; // freeze the game
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // unfreeze the game
        pausePanel.SetActive(false);
    }
}
