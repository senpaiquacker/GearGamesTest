using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewTab", menuName = "UI/Menu Tab")]
public class TabPrefab : ScriptableObject
{
    public string tabName;

    [SerializeField]
    private GameObject tabPrefab;

    public GameObject TabObject => tabPrefab;


#if UNITY_EDITOR
    private void OnValidate()
    {
        if (tabPrefab == null)
            return;
        if (!tabPrefab.TryGetComponent<MenuWindow>(out _))
        {
            Debug.LogError($"{name}: Assigned prefab does not contain MenuWindow component", this);
            tabPrefab = null;
        }
    }
#endif
}

public class TabPrefabEqualityComparer : IEqualityComparer<TabPrefab>
{
    public bool Equals(TabPrefab x, TabPrefab y) => x.tabName == y.tabName;

    public int GetHashCode(TabPrefab obj) => obj.tabName.GetHashCode();
}
