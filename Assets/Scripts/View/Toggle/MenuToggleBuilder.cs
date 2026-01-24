using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MenuToggleBuilder : IToggleBuilder
{
    private DiContainer _container;
    public MenuToggleBuilder(DiContainer container) => _container = container;

    public Dictionary<TabPrefab, ToggleElement> Build(MenuToggle toggleMenu, ToggleElement prefab, IEnumerable<TabPrefab> tabsList)
    {
        var result = new Dictionary<TabPrefab, ToggleElement>(new TabPrefabEqualityComparer());

        foreach (Transform child in toggleMenu.transform)
            GameObject.Destroy(child.gameObject);

        foreach (var tab in tabsList)
        {
            var gm = _container.InstantiatePrefab(prefab, toggleMenu.transform);
            _container.InjectGameObject(gm);
            var toggle = gm.GetComponent<ToggleElement>();
            toggle.Initialize(tab.tabName);
            result.Add(tab, toggle);
            toggle.GetComponent<TMP_Text>().ForceMeshUpdate(true);
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(toggleMenu.GetComponent<RectTransform>());
        return result;
    }
}
