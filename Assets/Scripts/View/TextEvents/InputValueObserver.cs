using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextAbstractor))]
public class InputValueObserver : MonoBehaviour
{
    public event Action ValueChanged;
    [SerializeField]
    private TextAbstractor text;

    private string old;
    private void Awake()
    {
        text.TextAbstractionUpdated += () =>
        {
            if (text.Observed != old)
                ValueChanged?.Invoke();
                old = text.Observed;
        };
    }

    private void OnDestroy()
    {
        text.TextAbstractionUpdated -= () =>
        {
            if (text.Observed != old)
                ValueChanged?.Invoke();

            old = text.Observed;
        };
    }
}
