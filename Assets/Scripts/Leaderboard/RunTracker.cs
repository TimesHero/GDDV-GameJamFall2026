using UnityEngine;
using UnityEngine.SceneManagement;

public class RunTracker : MonoBehaviour // counts deaths and time across all the levels
{
    public static RunTracker instance;

    public int deaths = 0;
    public float runTime = 0f;
    public bool runFinished = false; // true once the player makes it to the victory scene

    private bool isTiming = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded; // runs every time a scene loads
        Events.OnPlayerDied += AddDeath; // same event the death counter uses
    }

    private void OnDestroy()
    {
        if (instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded; // unsubscribe to prevent leaks
        Events.OnPlayerDied -= AddDeath;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Level 1") // starting level 1 means a new run
        {
            deaths = 0;
            runTime = 0f;
            runFinished = false;
        }

        if (scene.name == "Victory" && isTiming) // came straight from a level so the run is done
            runFinished = true;

        isTiming = scene.name.StartsWith("Level"); // only count time while in a level
    }

    private void Update()
    {
        if (isTiming)
            runTime += Time.deltaTime; // doesn't go up while paused since timeScale is 0
    }

    private void AddDeath()
    {
        if (isTiming)
            deaths++;
    }

    public void EndRun()
    {
        runFinished = false; // stops the same run being submitted twice
    }
}
