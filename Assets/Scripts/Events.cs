using UnityEngine;
using System;

public static class Events
{
    //For anyone looking at this and has no idea whats going on, 
    //ask Ford he taught me this and its wonderful
    public static event Action OnPlayerDied;
    public static void PlayerDied() //Call this to invoke the event, you can call this function anywhere
    {
        AudioM.instance.DeathSound();
        OnPlayerDied?.Invoke();

    }
}
