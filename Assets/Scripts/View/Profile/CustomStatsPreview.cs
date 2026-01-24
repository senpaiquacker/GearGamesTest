using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomStatsPreview : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private TMP_Text headerField;

    private string header;
    public string Header
    {
        get => header;
        set
        {
            header = value;
            headerField.text = header;
        }
    }

    [SerializeField]
    private TMP_Text subheaderField;

    private string subheader;
    public string Subheader
    {
        get => subheader;

        set
        {
            subheader = value;
            subheaderField.text = value;
        }
    }

    [SerializeField]
    private InputField pointsField;

    private int points;
    public int Points
    {
        get => points;
        set
        {
            points = value;
            pointsField.text = points.ToString();
            pointsField.onValueChanged.Invoke(pointsField.text);
        }
    }
}
