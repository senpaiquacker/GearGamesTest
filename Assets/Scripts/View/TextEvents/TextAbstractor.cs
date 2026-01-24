using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class TextAbstractor : MonoBehaviour
{
    public event Action TextAbstractionUpdated;
    [SerializeField]
    private InputField input;
    [SerializeField]
    private string observed;
    public string Observed => observed;
    public string Edited;

    public void ClearObservedText() => observed = "";
    private void Awake()
    {
        input.onValueChanged.AddListener((val) =>
        {
            observed = val;
            TextAbstractionUpdated?.Invoke();
        });
    }
}
