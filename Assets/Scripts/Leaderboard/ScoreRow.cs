using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreRow : MonoBehaviour // one line on the leaderboard
{
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI deathsText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private Image background;
    [SerializeField] private Color highlightColor = new Color(1f, 0.85f, 0.2f, 0.6f); // colour for the run that just finished

    public void SetRow(int rank, ScoreEntry entry, bool isCurrentRun)
    {
        rankText.text = rank + ".";
        nameText.text = entry.playerName;
        deathsText.text = entry.deaths.ToString();
        timeText.text = FormatTime(entry.time);

        if (isCurrentRun && background != null)
            background.color = highlightColor;
    }

    public static string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        return minutes + ":" + (seconds % 60f).ToString("00.00"); // looks like 1:05.32
    }
}
