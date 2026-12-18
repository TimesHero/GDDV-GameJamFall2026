using TMPro;
using UnityEngine;

public class NameEntry : MonoBehaviour // lets the player type their name after beating the game
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private GameObject nameEntryGroup; // the input and submit button, hidden after submitting
    [SerializeField] private TextMeshProUGUI runStatsText; // shows how the run went
    [SerializeField] private LeaderboardPanel leaderboardPanel;
    [SerializeField] private int maxNameLength = 10;

    private void Start()
    {
        nameInput.characterLimit = maxNameLength;

        if (RunTracker.instance == null || !RunTracker.instance.runFinished)
        {
            nameEntryGroup.SetActive(false); // no finished run so there's nothing to submit
            if (runStatsText != null) runStatsText.text = "";
            return;
        }

        if (runStatsText != null)
            runStatsText.text = "Deaths: " + RunTracker.instance.deaths + "   Time: " + ScoreRow.FormatTime(RunTracker.instance.runTime);
    }

    public void SubmitName()
    {
        string playerName = nameInput.text.Trim();
        if (playerName == "") playerName = "Nameless"; // in case they leave it blank

        ScoreEntry entry = new ScoreEntry();
        entry.playerName = playerName;
        entry.deaths = RunTracker.instance.deaths;
        entry.time = RunTracker.instance.runTime;

        LeaderboardManager.AddScore(entry);
        RunTracker.instance.EndRun();

        nameEntryGroup.SetActive(false);
        leaderboardPanel.HighlightRun(entry);
    }
}
