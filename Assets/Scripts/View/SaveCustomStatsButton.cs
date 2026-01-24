using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SaveCustomStatsButton : MonoBehaviour, IPointerClickHandler
{
    public event Action<PointerEventData> onClick;
    
    private bool Active;
    private TMP_Text text;
    [SerializeField]
    private TextStyleProvider provider;
    [SerializeField]
    private Sprite inactiveButton;
    [SerializeField]
    private Sprite activeButton;
    private void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (Active)
        {
            onClick?.Invoke(eventData);
            SetButtonInactive();
        }
    }

    public void SetButtonActive()
    {
        Active = true;
        GetComponent<Image>().sprite = activeButton;
        text.textStyle = TMP_Settings.defaultStyleSheet.GetStyle(provider.defaultButtonActiveFontName);
    }

    public void SetButtonInactive()
    {
        Active = false;
        GetComponent<Image>().sprite = inactiveButton;
        text.textStyle = TMP_Settings.defaultStyleSheet.GetStyle(provider.defaultButtonInactiveFontName);
    }
}
