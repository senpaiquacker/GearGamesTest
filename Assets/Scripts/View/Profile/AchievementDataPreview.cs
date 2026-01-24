using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class AchievementDataPreview : MonoBehaviour
{
    [SerializeField]
    private Image iconImage;

    private Sprite sprite;

    public Sprite IconImage
    {
        get => sprite;
        set
        {
            sprite = value;
            iconImage.sprite = sprite;
        }
    }

    [SerializeField]
    private TMP_Text nameText;

    private string achievementName;

    public string AchievementName
    {
        get => achievementName;
        set
        {
            achievementName = value;
            nameText.text = achievementName;
        }
    }

    [SerializeField]
    private TMP_Text dateText;

    private string dateAchieved;

    public string DateAchieved
    {
        get => dateAchieved;
        set
        {
            dateAchieved = value;
            dateText.text = dateAchieved;

        }
    }
}
