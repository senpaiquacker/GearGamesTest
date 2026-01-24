using System;
using System.Globalization;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextAbstractor))]
public class TextToTMPConverter : MonoBehaviour
{
    [SerializeField]
    private TextAbstractor text;
    [SerializeField]
    private TMP_Text actual;

    
    private void Awake()
    {
        
        text.TextAbstractionUpdated += () =>
        {
            actual.text = text.Edited;
        };
    }

    private void OnDestroy()
    {
        text.TextAbstractionUpdated -= () =>
        {
            actual.text = text.Edited;
        };
    }
}

