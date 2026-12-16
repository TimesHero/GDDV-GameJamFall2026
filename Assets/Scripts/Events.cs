using System;

public class Events
{
    public static event Action OnPlayerRespawn;
    public static void PlayerRespawn()
    {
        OnPlayerRespawn?.Invoke();
    }
}
