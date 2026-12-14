using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject settingsPanel;
    public void EnterGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OpenSettingsMenu()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }
    public void ReturnToMenu()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
