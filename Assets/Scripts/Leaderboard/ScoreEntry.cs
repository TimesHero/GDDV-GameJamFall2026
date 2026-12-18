using System.Collections.Generic;

[System.Serializable]
public class ScoreEntry // one finished run
{
    public string playerName;
    public int deaths;
    public float time; // in seconds
}

[System.Serializable]
public class ScoreList // JsonUtility can't save a list on its own so it goes in here
{
    public List<ScoreEntry> scores = new List<ScoreEntry>();
}
