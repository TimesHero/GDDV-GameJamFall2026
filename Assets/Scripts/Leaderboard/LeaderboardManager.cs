using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LeaderboardManager // saves and loads the scores, static like Events.cs so any script can use it
{
    private static ScoreList scoreList; // stays null until the save file is loaded
    private static string FilePath => Path.Combine(Application.persistentDataPath, "leaderboard.json");

    public static List<ScoreEntry> GetScores()
    {
        if (scoreList == null) Load();
        return scoreList.scores;
    }

    public static void AddScore(ScoreEntry entry)
    {
        if (scoreList == null) Load();

        scoreList.scores.Add(entry);
        scoreList.scores = scoreList.scores.OrderBy(s => s.deaths).ThenBy(s => s.time).ToList(); // fewest deaths first, fastest time breaks ties
        Save();
    }

    public static void ClearScores()
    {
        scoreList = new ScoreList(); // empty the list

        if (File.Exists(FilePath))
            File.Delete(FilePath); // delete the save file too
    }

    private static void Load()
    {
        if (File.Exists(FilePath))
        {
            string json = File.ReadAllText(FilePath);
            scoreList = JsonUtility.FromJson<ScoreList>(json);
        }

        if (scoreList == null)
            scoreList = new ScoreList(); // no save file yet so start with an empty list
    }

    private static void Save()
    {
        string json = JsonUtility.ToJson(scoreList, true);
        File.WriteAllText(FilePath, json);
    }
}
