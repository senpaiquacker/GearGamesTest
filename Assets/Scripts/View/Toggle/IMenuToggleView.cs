using System;

public interface IMenuToggleView
{
    event Action<ToggleElement> OnSelectedChanged;
}
