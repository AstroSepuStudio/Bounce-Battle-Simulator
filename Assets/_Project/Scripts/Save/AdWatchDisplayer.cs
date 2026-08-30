using TMPro;
using UnityEngine;

public class AdWatchDisplayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI watchCountTxt;
    [SerializeField] string adKey = "diamond";
    [SerializeField] string prefix;

    void Start()
    {
        SaveDataManager.Instance.AdWatches.OnWatchCountChanged -= HandleWatchCountChanged;
        SaveDataManager.Instance.AdWatches.OnWatchCountChanged += HandleWatchCountChanged;

        Refresh();
    }

    void OnDestroy()
    {
        if (SaveDataManager.Instance == null) return;
        SaveDataManager.Instance.AdWatches.OnWatchCountChanged -= HandleWatchCountChanged;
    }

    void Refresh()
    {
        int watched = SaveDataManager.Instance.AdWatches.GetWatchesToday(adKey);
        SetText(watched);
    }

    void HandleWatchCountChanged(string key, int count)
    {
        if (key != adKey) return;
        SetText(count);
    }

    void SetText(int watched)
    {
        watchCountTxt.text = prefix + $"{watched}/{SaveDataManager.Instance.AdWatches.DailyDiamondCap}";
    }
}
