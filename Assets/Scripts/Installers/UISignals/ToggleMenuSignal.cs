

public sealed class ToggleMenuSignal
{
    public MenuToggle View { get; private set; }

    public ToggleMenuSignal(MenuToggle view)
    {
        View = view;
    }
}
