using System;
using UnityEngine;

public class MenuTabPlaceHolder : MonoBehaviour
{
    private (string, GameObject) currentWindow;

    [SerializeField]
    private Locator locator;

    public void RemoveWindow()
    {
        currentWindow = (string.Empty, null);
        gameObject.SetActive(false);
    }

    public void ReplaceWindow(string name, GameObject window)
    {
        if (window == currentWindow.Item2)
            return;

        gameObject.SetActive(true);

        Destroy(currentWindow.Item2);

        currentWindow = (name, window);
        var t = currentWindow.Item2.GetComponent<RectTransform>();
        var a = locator.GetComponent<RectTransform>();

        t.SetParent(locator.GetComponent<RectTransform>().parent);
        t.anchorMax = a.anchorMax;
        t.anchorMin = a.anchorMin;
        t.sizeDelta = a.sizeDelta;
        t.anchoredPosition = a.anchoredPosition;
        t.localRotation = a.localRotation;
        t.localScale = a.localScale;
        

        
        
    }

}
