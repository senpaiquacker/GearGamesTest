using UnityEngine;

public class LastMatchSignal
{

    public LastMatchesView View { get; private set; }

    public LastMatchSignal(LastMatchesView view)
    {
        View = view;
    }
}
