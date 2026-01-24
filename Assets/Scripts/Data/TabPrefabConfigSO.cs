using UnityEngine;

[CreateAssetMenu(fileName = "NewTabPrefabConfig", menuName = "UI/Menu Tabs Config")]
public class TabPrefabConfigSO : ScriptableObject
{
    [SerializeField]
    private TabPrefab[] prefabs;

    public TabPrefab[] Prefabs => prefabs;
}