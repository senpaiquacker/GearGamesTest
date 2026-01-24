using UnityEngine;

[CreateAssetMenu(fileName = "UIStyle", menuName = "UI/Create UI Style Sheet")]
public class UIPrefabsLib : ScriptableObject
{
    [SerializeField]
    public GameObject togglePrefabStyle;


#if UNITY_EDITOR
    private void OnValidate()
    {
        if (togglePrefabStyle == null)
            return;
        if(!togglePrefabStyle.TryGetComponent<ToggleElement>(out _))
        {
            Debug.LogError($"{name}: Assigned prefab does not contain ToggleElement component", this);
            togglePrefabStyle = null;
        }
    }
#endif
}
