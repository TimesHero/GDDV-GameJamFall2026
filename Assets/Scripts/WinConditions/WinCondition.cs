using UnityEngine;

public abstract class WinCondition : MonoBehaviour // base for every win condition, can't be added on its own
{
    public abstract bool IsMet(); // each condition says if it's been met
}
