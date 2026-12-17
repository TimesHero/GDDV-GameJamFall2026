
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    // Reference to the coin counter UI
    public TextMeshProUGUI coinText;

    // Total number of collected coins
    public int coins = 0;

    void Start()
    {
        // Display the starting coin count
        UpdateCoinText();
    }

    public void AddCoin()
    {
        // Increase the coin count
        coins++;

        // Update the UI
        UpdateCoinText();
    }

    void UpdateCoinText()
    {
        // Display the current coin count
        coinText.text = "Points: " + coins;
    }
}
