using UnityEngine;

public class CustomStatsSignal
{
    public CustomStatsView View { get; private set; }

    public CustomStatsSignal(CustomStatsView view)
    {
        View = view;
    }
}
