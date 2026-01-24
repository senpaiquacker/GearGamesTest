using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(TextAbstractor))]
public class PointsValidator : MonoBehaviour
{
    [SerializeField]
    private TextAbstractor input;
    [SerializeField]
    private Text text;
    private CultureInfo culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
    private void Awake()
    {
        culture.NumberFormat.CurrencyGroupSeparator = " ";
        culture.NumberFormat.CurrencySymbol = "Pt.";
        culture.NumberFormat.CurrencyPositivePattern = 3;

        input.TextAbstractionUpdated += () =>
        {
            if (int.TryParse(input.Observed, out var points))
                input.Edited = points.ToString("C0", culture);
            else input.ClearObservedText();

        };
    }

    private void OnDestroy()
    {
        input.TextAbstractionUpdated -= () =>
        {
            if (int.TryParse(input.Observed, out var points))
                input.Edited = points.ToString("C0", culture);
            else input.ClearObservedText();
        };
    }
}
