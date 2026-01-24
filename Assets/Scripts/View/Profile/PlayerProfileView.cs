using TMPro;
using UnityEngine;
using Zenject;

public class PlayerProfileView : MonoBehaviour
{
    [Inject] private SignalBus _bus;

    [SerializeField]
    public ExpView XPView;

    [SerializeField]
    private TMP_Text nickname;

    private string nick;
    public string NickName
    {
        get
        {
            return nick;
        }
        set
        {
            nick = value;
            nickname.text = $"#{nick}";
        }
    }

    [SerializeField]
    private TMP_Text levelText;

    private int level;

    public int Level
    {
        get => level;
        set
        {
            level = value;
            levelText.text = $"Level {level}:";
        }
    }

    private void Awake()
    {
        _bus.Fire(new PlayerProfileSignal(this));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
