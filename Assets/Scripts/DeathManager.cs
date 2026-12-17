
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class DeathManager : MonoBehaviour
{
    // Reference to the death counter UI text
    public TextMeshProUGUI deathText;

    // Stores the total number of deaths
    public int deaths = 0;

    void OnEnable()
    {
        Events.OnPlayerDied += AddDeath; //Subscribe to an event
       
    }

    void OnDisable()
    {
       
        Events.OnPlayerDied -= AddDeath; //Unsubscribe to prevent leaks
    }

    //Now we don't need the DeathManager directly connected to the player!
    //I love events

    void Start()
    {
        // Display the initial death count
        UpdateDeathText();
    }

    public void AddDeath()
    {
        // Increase the death count by one
        deaths++;

        // Update the UI
        UpdateDeathText();
    }

    void UpdateDeathText()
    {
        // Display the current number of deaths
        deathText.text = "Deaths: " + deaths;
    }
}
