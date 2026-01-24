using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class ProgressBar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private float targetWidth = -1;
    [SerializeField]
    private float currentWidth = 0;
    
    public IPercentageProvider provider;

    private RectTransform rectTransform;
    
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (targetWidth < 0)
            targetWidth = rectTransform.sizeDelta.x;
    }
    private void Update()
    {
        currentWidth = Mathf.Clamp(provider != null ? provider.ProvidePercentage() : 0f, 0f, 1f) * targetWidth;
        rectTransform.sizeDelta = Vector2.right * currentWidth + Vector2.up * rectTransform.sizeDelta.y;
    }
}
