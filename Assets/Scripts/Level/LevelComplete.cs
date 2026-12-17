using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;
    [SerializeField] private GameObject completionText;
    bool gameEndedSFX = false;
    private void Start()
    {
        completionText.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameEndedSFX && other.CompareTag("Player"))
        {
            gameEndedSFX= true;
            AudioM.instance.VictorySound();
            completionText.SetActive(true);
            PlayerMovement.event_playerDies.Invoke(); // this is to stop obstacles form killing player when they win, it does not kill the player btw
            StartCoroutine(LoadSceneOnDelay());
            // sorry for the terriable name my brother used my laptop :(((

        }
    }


    IEnumerator LoadSceneOnDelay()
    {
        yield return new WaitForSeconds(2f);
       SceneManager.LoadScene(sceneToLoad);
    }
}