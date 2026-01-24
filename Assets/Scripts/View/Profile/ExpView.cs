using TMPro;
using UnityEngine;
[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class ExpView : IPercentageProvider
{
    [SerializeField, Min(0f)]
    private int current;
    public int Current 
    { 
        get { return current; }
        set
        {
            current = Mathf.Clamp(value, 0, required);
            UpdateText();
        }
    }

    [SerializeField, Min(0f)]
    private int required;
    public int Required
    {
        get { return required; }
        set
        {
            required = value > 0 ? value : 0;
            UpdateText();
        }
    }


    private TMP_Text text;

    public override float ProvidePercentage()
    {
        return ((float)current) / ((float)required);
    }

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    private void UpdateText()
    {
        text = text ?? GetComponent<TMP_Text>();
        if (text != null)
            text.text = $"{current}/{required}";
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        current = Mathf.Clamp(current, 0, required);
        UpdateText();
    }
#endif
}
