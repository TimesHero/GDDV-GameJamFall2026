using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerMovement player;
    [SerializeField] TextMeshProUGUI winText;
    [SerializeField] TextMeshProUGUI deathText;
    public void Pause()
    {
        Time.timeScale = 0;
    }

    public void Resume()
    {
        Time.timeScale = 1;
    }

    public void TriggerWin()
    {
        winText.gameObject.SetActive(true);
    }
    public void ShowDeathText(bool val)
    {
        deathText.gameObject.SetActive(val);
    }
}
