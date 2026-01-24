using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class ToggleElement : MonoBehaviour, IToggleElement, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public MenuToggle parent { get => transform.parent.GetComponent<MenuToggle>(); }

    private TextMeshProUGUI tmp;
    [SerializeField]
    private TextStyleProvider provider;

    public event Action selected;
    public event Action deselected;


    public void OnSelected()
    {
        selected?.Invoke();
    }

    public void OnDeselected()
    {
        deselected?.Invoke();
    }

    public void Initialize(string name)
    {
        this.name = name;
        if (tmp != null)
            tmp.text = name;
    }

    private void Awake()
    {
        tmp = GetComponent<TextMeshProUGUI>();
        selected += () =>
        {
            tmp.font = provider.clickedFont;
            tmp.textStyle = provider.defaultStyle.GetStyle(provider.clickedFontStyleName);
        };
        deselected += () =>
        {
            tmp.font = provider.defaultFont;
            tmp.textStyle = provider.defaultStyle.GetStyle(provider.defaultFontStyleName);
        };
        
    }

    private void OnDestroy()
    {
        selected -= () =>
        {
            tmp.font = provider.clickedFont;
            tmp.textStyle = provider.defaultStyle.GetStyle(provider.clickedFontStyleName);
        };
        deselected -= () =>
        {
            tmp.font = provider.defaultFont;
            tmp.textStyle = provider.defaultStyle.GetStyle(provider.defaultFontStyleName);
        };
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (parent == null)
            return;
        parent.Selected = this;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (parent == null)
            return;
        parent.Hovered = this;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (parent?.Hovered == this)
            parent.Hovered = null;
    }
}
