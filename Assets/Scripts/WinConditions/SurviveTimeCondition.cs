using UnityEngine;

public class SurviveTimeCondition : WinCondition // player has to stay alive for a set time
{
    [SerializeField] float secondsToSurvive = 30f; // how long the player has to last

    public override bool IsMet()
    {
        return Time.timeSinceLevelLoad >= secondsToSurvive; // time since the level started
    }
}
