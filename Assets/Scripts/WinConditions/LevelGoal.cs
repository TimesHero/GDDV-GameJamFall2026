using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour // checks the win conditions and wins the level
{
    public enum WinRule { All, Any } // All = every condition has to be met, Any = just one

    [SerializeField] WinRule rule = WinRule.All;
    [SerializeField] List<WinCondition> conditions; // drag the win conditions for this level in here
    [SerializeField] PlayerMovement player; // so you can't win while dead

    [Header("When Won")]
    [SerializeField] GameObject levelCompletePopup; // shows when the level is won
    [SerializeField] string nextScene = "LevelPicker"; // scene to load after winning
    [SerializeField] float loadDelay = 2f; // how long to wait before loading it

    bool hasWon = false; // stops it winning more than once

    void Start()
    {
        if (levelCompletePopup != null)
            levelCompletePopup.SetActive(false); // hide it
    }

    void Update()
    {
        if (hasWon || conditions.Count == 0) return;
        if (player != null && player.IsDead()) return; // dead players can't win

        bool won;
        if (rule == WinRule.All)
            won = AllMet();
        else
            won = AnyMet();

        if (won)
            Win();
    }

    bool AllMet()
    {
        foreach (WinCondition condition in conditions)
        {
            if (condition == null) continue; // skips empty slots
            if (!condition.IsMet()) return false; // one isn't met yet
        }
        return true;
    }

    bool AnyMet()
    {
        foreach (WinCondition condition in conditions)
        {
            if (condition == null) continue; // skips empty slots
            if (condition.IsMet()) return true; // one is met so that's enough
        }
        return false;
    }

    void Win()
    {
        hasWon = true;

        if (AudioM.instance != null) //makes sure AudioM isn't missing
            AudioM.instance.VictorySound();

        if (levelCompletePopup != null)
            levelCompletePopup.SetActive(true); // show level complete

        StartCoroutine(LoadNextScene());
    }

    IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(loadDelay); // wait so the player sees the popup
        Time.timeScale = 1f; // in case it was paused
        SceneManager.LoadScene(nextScene);
    }
}
