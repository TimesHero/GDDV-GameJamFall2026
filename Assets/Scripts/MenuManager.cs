using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private string playerTestScene;
    [SerializeField] private string LevelPicker;


    private float pastTimeScale; // get past time scale when paused
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(playerTestScene);
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            this.TogglePause();
        }
    }

    public void TogglePause()
    {
        if (pauseMenu == null)
            return;

        if (pauseMenu.activeSelf)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        pastTimeScale = Time.timeScale; // get the timescale when paused
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
    }

    public void ReturnTolevelMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelPicker");
    }

    public void ResumeGame()
    {
        Time.timeScale = pastTimeScale; // restore the time scale from when the game was paused
        pauseMenu.SetActive(false);
    }

    

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}