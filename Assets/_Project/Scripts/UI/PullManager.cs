using System.Collections.Generic;
using UnityEngine;

public class PullManager : MonoBehaviour
{
    [SerializeField] MainMenuManager menuManager;
    [SerializeField] GameObject bannerData;
    [SerializeField] GachaResultsPanel resultsPanel;
    [SerializeField] int multiPullCount = 10;
    [SerializeField] GameObject dailyPullReady;

    readonly List<GachaPullResult> multiPullBuffer = new();

    private void Start()
    {
        bannerData.SetActive(false);

        SaveDataManager.Instance.Gacha.OnFreePull -= OnFreePull;
        SaveDataManager.Instance.Gacha.OnFreePull += OnFreePull;

        dailyPullReady.SetActive(RewardedAdManager.Instance.IsAdReady("free_pull"));
    }

    private void OnDestroy()
    {
        SaveDataManager.Instance.Gacha.OnFreePull -= OnFreePull;
    }

    void OnFreePull()
    {
        string error = SaveDataManager.Instance.Gacha.TryPull(out GachaPullResult result, true);

        if (!error.Equals(""))
        {
            Debug.Log($"Can't pull: {error}");
            return;
        }

        resultsPanel.Show(new List<GachaPullResult> { result });
        dailyPullReady.SetActive(RewardedAdManager.Instance.IsAdReady("free_pull"));
    }

    public void PullSingle()
    {
        string error = SaveDataManager.Instance.Gacha.TryPull(out GachaPullResult result);

        if (!error.Equals(""))
        {
            Debug.Log($"Can't pull: {error}");
            return;
        }

        resultsPanel.Show(new List<GachaPullResult> { result });
    }

    public void PullMulti()
    {
        if (!SaveDataManager.Instance.Gacha.EnoughForTenPull) return;

        multiPullBuffer.Clear();

        for (int i = 0; i < multiPullCount; i++)
        {
            SaveDataManager.Instance.Gacha.TryPull(out GachaPullResult result);
            multiPullBuffer.Add(result);
        }

        if (multiPullBuffer.Count > 0)
            resultsPanel.Show(new List<GachaPullResult>(multiPullBuffer));
        else
            Debug.Log("Multi-pull failed: not enough Diamonds for even one pull.");
    }

    public void OpenBannerData()
    {
        menuManager.SetInteractableConstantButtons(false);
        bannerData.SetActive(true);
    }

    public void CloseBannerData()
    {
        menuManager.SetInteractableConstantButtons(true);
        bannerData.SetActive(false);
    }
}
