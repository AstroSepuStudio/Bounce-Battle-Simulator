using System;
using System.Collections.Generic;
using Unity.Services.LevelPlay;
using UnityEngine;

[Serializable]
public class RewardedAdUnitConfig
{
    public string Key;
    public string AdUnitId;
}

public class RewardedAdManager : MonoBehaviour
{
    public static RewardedAdManager Instance { get; private set; }
    public static string DiamondID = "diamond";
    public static string FreePullID = "free_pull";

    [Header("LevelPlay")]
    [SerializeField] string appKey;
    [SerializeField] RewardedAdUnitConfig[] adUnits;

    readonly Dictionary<string, LevelPlayRewardedAd> ads = new();

    bool sdkInitialized;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LevelPlay.OnInitSuccess += HandleInitSuccess;
        LevelPlay.OnInitFailed += HandleInitFailed;
        LevelPlay.SetMetaData("is_test_suite", "enable");
        LevelPlay.Init(appKey);
    }

    void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= HandleInitSuccess;
        LevelPlay.OnInitFailed -= HandleInitFailed;

        foreach (var kvp in ads)
            kvp.Value.DestroyAd();
    }

    void HandleInitSuccess(LevelPlayConfiguration config)
    {
        Debug.Log($"Level play sdk initialized: {config.IsAdQualityEnabled}");
        MessageWindowManager.Instance.Show("LevelPlay", $"SDK initialized. AdQuality: {config.IsAdQualityEnabled}");

        sdkInitialized = true;
        
        foreach (var unit in adUnits)
        {
            if (string.IsNullOrEmpty(unit.Key) || string.IsNullOrEmpty(unit.AdUnitId))
            {
                Debug.LogWarning("[RewardedAdManager] Skipping ad unit with missing Key or AdUnitId.");
                MessageWindowManager.Instance.Show("LevelPlay", $"Skipped ad unit — missing Key or AdUnitId.");
                continue;
            }

            string key = unit.Key;
            LevelPlayRewardedAd ad = CreateRewardedAd(key, unit.AdUnitId);
            ads[key] = ad;
            ad.LoadAd();
        }
    }

    LevelPlayRewardedAd CreateRewardedAd(string key, string adUnitId)
    {
        var ad = new LevelPlayRewardedAd(adUnitId);
        ad.OnAdLoaded += OnAdLoaded;
        ad.OnAdLoadFailed += OnAdLoadFailed;
        ad.OnAdDisplayed += OnAdDisplayed;
        ad.OnAdDisplayFailed += OnAdDisplayFailed;
        ad.OnAdRewarded += (info, reward) => HandleAdRewarded(key, info, reward);
        ad.OnAdClicked += OnAdClicked;
        ad.OnAdClosed += info =>
        {
            OnAdClosed(info);
            ad.LoadAd();
        };
        ad.OnAdInfoChanged += OnAdInfoChanged;
        return ad;
    }

    void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Rewarded ad loaded with ad info {adInfo.AdUnitName}");
        MessageWindowManager.Instance.Show("Ad Loaded", adInfo.AdUnitName);
    }

    void OnAdLoadFailed(LevelPlayAdError adError)
    {
        Debug.Log($"Rewarded ad failed to load with ad error {adError}");
        MessageWindowManager.Instance.Show("Ad Load FAILED", adError.ToString());
    }

    void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"Rewarded ad displayed with ad info {adInfo.AdUnitName}");
        MessageWindowManager.Instance.Show("Ad Displayed", adInfo.AdUnitName);
    }

    void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.Log($"Rewarded ad failed to display with ad info: {adInfo.AdUnitName} and error: {error}");
        MessageWindowManager.Instance.Show("Ad Display FAILED", $"{adInfo.AdUnitName}: {error}");
    }

    void HandleAdRewarded(string key, LevelPlayAdInfo adInfo, LevelPlayReward adReward)
    {
        Debug.Log($"Rewarded ad gained reward with adInfo {adInfo.AdUnitName} and reward {adReward.Name}");
        MessageWindowManager.Instance.Show("Reward Granted", $"{adReward.Name} x{adReward.Amount} ({adInfo.AdUnitName})");

        SaveDataManager.Instance.AdWatches.RecordWatch(key);

        if (adReward.Name.Equals(DiamondID))
            SaveDataManager.Instance.Currency.AddDiamonds(adReward.Amount);
        else if (adReward.Name.Equals(FreePullID))
            SaveDataManager.Instance.Gacha.GrantFreePull();
    }

    void OnAdClicked(LevelPlayAdInfo adInfo) => Debug.Log($"Rewarded ad clicked with ad info {adInfo.AdUnitName}");

    void OnAdClosed(LevelPlayAdInfo adInfo) => Debug.Log($"Rewarded ad closed with ad info {adInfo.AdUnitName}");

    void OnAdInfoChanged(LevelPlayAdInfo adInfo) => Debug.Log($"Rewarded ad info changed with ad info {adInfo.AdUnitName}");

    void HandleInitFailed(LevelPlayInitError error)
    {
        Debug.LogWarning($"[RewardedAdManager] LevelPlay init failed: {error}");
        MessageWindowManager.Instance.Show("LevelPlay INIT FAILED", error.ToString());
    }

    public bool IsAdReady(string key)
    {
        return sdkInitialized && ads.TryGetValue(key, out var ad) && ad.IsAdReady();
    }

    public void ShowAd(string key)
    {
        if (!SaveDataManager.Instance.AdWatches.CanWatch(key))
        {
            Debug.Log($"Daily cap reached for '{key}'.");
            MessageWindowManager.Instance.Show("Ad Blocked", $"Daily cap reached for '{key}'.");
            return;
        }

        if (SaveDataManager.Instance.IAP.IsAdFreeActive)
        {
            SaveDataManager.Instance.AdWatches.RecordWatch(key);

            if (key == DiamondID)
                SaveDataManager.Instance.Currency.AddDiamonds(60);
            else if (key == FreePullID)
                SaveDataManager.Instance.Gacha.GrantFreePull();

            return;
        }

        if (!IsAdReady(key))
        {
            Debug.Log($"Rewarded ad failed to load because is not ready");
            MessageWindowManager.Instance.Show("Ad Blocked", $"'{key}' not ready yet — still loading or no fill.");
            return;
        }

        ads[key].ShowAd();
    }

    public void LaunchTestSuite() => LevelPlay.LaunchTestSuite();
}
