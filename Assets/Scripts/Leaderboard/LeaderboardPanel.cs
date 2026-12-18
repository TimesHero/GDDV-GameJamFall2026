using System.Collections.Generic;
using UnityEngine;

public class LeaderboardPanel : MonoBehaviour // makes a row for each score
{
    [SerializeField] private Transform rowParent; // the object with the vertical layout group, only rows go in here
    [SerializeField] private ScoreRow rowPrefab;
    [SerializeField] private int maxRows = 10; // how many scores to show

    private ScoreEntry currentRun; // the run to highlight, null if there isn't one

    private void OnEnable()
    {
        ShowScores(); // refresh every time the panel opens
    }

    private void Update()
    {
        bool holdingCtrlShift = Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift);

        if (holdingCtrlShift && Input.GetKeyDown(KeyCode.Delete)) // secret key to clear the leaderboard
        {
            LeaderboardManager.ClearScores();
            currentRun = null;
            ShowScores();
        }
    }

    public void HighlightRun(ScoreEntry run)
    {
        currentRun = run;
        ShowScores();
    }

    private void ShowScores()
    {
        foreach (Transform child in rowParent)
            Destroy(child.gameObject); // clear out the old rows

        List<ScoreEntry> scores = LeaderboardManager.GetScores();

        for (int i = 0; i < scores.Count && i < maxRows; i++)
            AddRow(i + 1, scores[i]);

        int currentRank = scores.IndexOf(currentRun) + 1; // 0 if there's no current run
        if (currentRank > maxRows)
            AddRow(currentRank, currentRun); // didn't make the top scores but still show where they placed
    }

    private void AddRow(int rank, ScoreEntry entry)
    {
        ScoreRow row = Instantiate(rowPrefab, rowParent); // spawn the row inside the layout group
        row.SetRow(rank, entry, entry == currentRun);
    }
}
