using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatchMiniPreview : MonoBehaviour
{
    [SerializeField]
    private Image matchResultImage;

    private Sprite resultIcon;
    public Sprite MatchResultIcon
    {
        get => resultIcon;
        set
        {
            resultIcon = value;
            matchResultImage.sprite = resultIcon;
        }
    }

    [SerializeField]
    private TMP_Text matchMakingText;

    private string matchMaking;
    public string MatchMaking
    {
        get => matchMaking;

        set
        {
            matchMaking = value;
            matchMakingText.text = value;
        }
    }

    [SerializeField]
    private TMP_Text matchModeText;

    private string matchMode;
    public string MatchMode
    {
        get => matchMode;
        set
        {
            matchMode = value;
            matchModeText.text = value;
        }
    }
}
