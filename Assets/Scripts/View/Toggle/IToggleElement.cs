public interface IToggleElement
{
    public MenuToggle parent { get; }
    public void OnSelected();
    public void OnDeselected();
}

