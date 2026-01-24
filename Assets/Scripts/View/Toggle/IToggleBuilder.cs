using System.Collections.Generic;

public interface IToggleBuilder
{
    Dictionary<TabPrefab, ToggleElement> Build(MenuToggle toggleMenu, ToggleElement prefab, IEnumerable<TabPrefab> tabsList);
}
