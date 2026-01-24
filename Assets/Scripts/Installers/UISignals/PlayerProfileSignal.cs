using UnityEngine;

public class PlayerProfileSignal
{
    public PlayerProfileView View { get; private set; }

    public PlayerProfileSignal(PlayerProfileView view)
    {
        View = view;
    }
}
