using System.Collections.Generic;
using UnityEngine;

public class CollectAllCondition : WinCondition // player has to pick up every item in the list
{
    [SerializeField] List<GameObject> itemsToCollect; // drag the collectibles in here

    public override bool IsMet()
    {
        foreach (GameObject item in itemsToCollect)
        {
            if (item != null && item.activeInHierarchy) // still showing so not collected yet
                return false;
        }
        return true;
    }
}
