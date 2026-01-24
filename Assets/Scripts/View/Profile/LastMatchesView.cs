using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class LastMatchesView : MonoBehaviour
{
    [Inject] private SignalBus _bus;

    [SerializeField]
    private int LastMatchesAmount = 3;

    [SerializeField]
    private MatchMiniPreview previewPrefab;

    private Queue<MatchMiniPreview> currentPreviews = new Queue<MatchMiniPreview>();
    private void Awake()
    {
        _bus.Fire(new LastMatchSignal(this));
    }

    public void AddLastMatch(Sprite icon, string matchmaking, string mode)
    {
        if(currentPreviews.Count > 0)
        {
            var k = new GameObject("Spacer", new[] { typeof(RectTransform), typeof(LayoutElement) });
            k.GetComponent<RectTransform>().SetParent(transform);
            var SpacerLayout = k.GetComponent<LayoutElement>();
            SpacerLayout.preferredWidth = 0;
            SpacerLayout.flexibleWidth = 1;
        }
        var newEl = Instantiate(previewPrefab, transform);

        newEl.MatchResultIcon = icon;
        newEl.MatchMaking = matchmaking;
        newEl.MatchMode = mode;

        currentPreviews.Enqueue(newEl);
        if (currentPreviews.Count > LastMatchesAmount)
            Destroy(currentPreviews.Dequeue().gameObject);
    }
}
