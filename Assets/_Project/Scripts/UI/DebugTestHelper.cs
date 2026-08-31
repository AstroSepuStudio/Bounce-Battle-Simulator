using UnityEngine;

public class DebugTestHelper : MonoBehaviour
{
    public void SimulateNextSubscriptionDay()
        => SaveDataManager.Instance.IAP.Debug_SimulateNextSubscriptionDay();

    public void ExpireSubscriptionNow()
        => SaveDataManager.Instance.IAP.Debug_ExpireSubscriptionNow();

    public void ResetDiamondAdWatches()
        => SaveDataManager.Instance.AdWatches.Debug_ResetWatchesToday(RewardedAdManager.DiamondID);

    public void ResetFreePullAdWatches()
        => SaveDataManager.Instance.AdWatches.Debug_ResetWatchesToday(RewardedAdManager.FreePullID);

    public void ClearSaveFile()
        => SaveDataManager.Instance.ResetSave();
}
