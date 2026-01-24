using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MenuToggle : MonoBehaviour
{
    [Inject] private SignalBus _bus;

    [SerializeField]
    private Sprite selectedSprite;

    private GameObject selectedMarker;

    [SerializeField]
    private ToggleElement selected;
    public ToggleElement Selected
    {
        get { return selected; }
        set
        {
            if (selected == value)
                return;
            if(selected != null)
                selected.OnDeselected();
            selected = value;
            selected.OnSelected();
        }
    }

    [SerializeField]
    private ToggleElement hovered;
    public ToggleElement Hovered
    {
        get { return hovered; }
        set
        {
            
            if (hovered == value)
                return;
            hovered = value;
            if (hovered == null)
                MoveMarkerTo(selected);
            else
                MoveMarkerTo(hovered);
        }
    }

    public List<ToggleElement> initialized;
    private void Awake()
    {
        _bus.Fire(new ToggleMenuSignal(this));
    }
    private void Start()
    {
        
        Refresh();
        if (initialized.Count() > 0)
            Selected = initialized.First();
        if (Application.isPlaying)
            MoveMarkerTo(null);
    }

    private void OnDestroy()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            DestroyImmediate(selectedMarker);
        else
#endif
            Destroy(selectedMarker);
    }

    void Refresh()
    {
        initialized = GetComponentsInChildren<ToggleElement>().Where(a => a.transform.parent == transform).ToList();
    }
    void Update()
    {
        Refresh();
    }

    private void MoveMarkerTo(ToggleElement toggleSelection)
    {


        if(selectedMarker == null)
            PrepareMarker();

        if (toggleSelection == null)
        {
            
            selectedMarker.SetActive(false);
            var r = selectedMarker.GetComponent<RectTransform>();
            r.SetParent(transform);
            r.anchoredPosition = Vector2.zero;
            return;
        }

        if (!selectedMarker.activeSelf)
            selectedMarker.SetActive(true);

        var rect = selectedMarker.GetComponent<RectTransform>();

        var targetSize = toggleSelection.GetComponent<RectTransform>().sizeDelta;
        rect.SetParent(toggleSelection.transform);

        selectedMarker.transform.DOKill(); 

        rect.DOAnchorPos(Vector2.zero, 0.3f).SetEase(Ease.OutCubic);
        rect.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutCubic);     
        rect.DOSizeDelta(targetSize, 0.3f).SetEase(Ease.OutCubic);

    }

    private void PrepareMarker()
    {
        
        selectedMarker = new GameObject("marker", new[] { typeof(RectTransform), typeof(Image) });
        selectedMarker.GetComponent<RectTransform>().SetParent(transform);
        var img = selectedMarker.GetComponent<Image>();
        
        img.raycastTarget = false;
        img.type = Image.Type.Sliced;
        if (selectedSprite == null)
        {
            selectedSprite = img.sprite;
        }
        img.sprite = selectedSprite;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (selectedMarker == null)
            return;
        var img = selectedMarker.GetComponent<Image>();
        if (selectedSprite != null && img.sprite != selectedSprite)
        {
            img.sprite = selectedSprite;
        }
    }
#endif
}
