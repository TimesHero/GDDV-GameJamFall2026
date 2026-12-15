using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
        //FMODUnity.RuntimeManager.PlayOneShot("event:/UI Button", transform.position);
    }
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        //FMODUnity.RuntimeManager.PlayOneShot("event:/UI Button", transform.position);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit");
        //FMODUnity.RuntimeManager.PlayOneShot("event:/UI Button", transform.position);
    }
}
