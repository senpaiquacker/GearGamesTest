using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CustomStatsView : MonoBehaviour
{
    [Inject] private SignalBus _bus;

    [SerializeField]
    private CustomStatsPreview prefab;
    [SerializeField]
    private SaveCustomStatsButton button;

    private List<CustomStatsPreview> currentPreviews = new List<CustomStatsPreview>();
    private void Awake()
    {
        _bus.Fire(new CustomStatsSignal(this));
    }

    public void AddCustomParam(string header, string subheader, int points)
    {
        var newEl = Instantiate(prefab, transform);
        currentPreviews.Add(newEl);
        newEl.Header = header;
        newEl.Subheader = subheader;
        newEl.Points = points;
        newEl.GetComponentInChildren<InputValueObserver>().ValueChanged += () => button.SetButtonActive();

    }
}
