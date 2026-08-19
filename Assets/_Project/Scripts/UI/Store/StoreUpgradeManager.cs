using System.Collections.Generic;
using UnityEngine;

public class StoreUpgradeManager : MonoBehaviour
{
    [SerializeField] Transform contentParent;
    [SerializeField] GameObject columnPrefab;
    [SerializeField] StoreUpgradeDBSO upgrades;

    readonly List<StoreUpgradeSlot> upgradeSlots = new();

    void Start()
    {
        int q = Mathf.CeilToInt(upgrades.Upgrades.Length / 3f);
        for (int i = 0; i < q; i++)
        {
            GameObject column = Instantiate(columnPrefab, contentParent);
            StoreUpgradeSlot[] slots = column.GetComponentsInChildren<StoreUpgradeSlot>();
            upgradeSlots.AddRange(slots);
        }

        for (int i = 0; i < upgrades.Upgrades.Length; i++)
        {
            upgradeSlots[i].SetData(this, upgrades.Upgrades[i]);
        }
    }

    public void OnSlotSelected(StoreUpgradeSO upgradeSO)
    {
        if (upgradeSO == null) return;

        string msg = SaveDataManager.Instance.TryPurchaseUpgrade(upgradeSO);
        if (!msg.Equals(""))
        {
            // TODO: feedback for failed purchase (not enough gold / already max level).
            Debug.Log($"Can't buy upgrade: {msg}");
            return;
        }

        StoreUpgradeSlot slot = FindSlot(upgradeSO);
        if (slot != null)
            slot.RefreshLevelDisplay();
    }

    StoreUpgradeSlot FindSlot(StoreUpgradeSO upgradeSO)
    {
        foreach (var slot in upgradeSlots)
            if (slot.UpgradeSO == upgradeSO)
                return slot;
        return null;
    }

    public void OnSlotHold(StoreUpgradeSO upgradeSO)
    {
        if (upgradeSO == null) return;

        string msg = SaveDataManager.Instance.TryRefundUpgrade(upgradeSO);
        if (!msg.Equals(""))
        {
            // TODO: feedback for failed refund (nothing to refund).
            Debug.Log($"Can't refund upgrade: {msg}");
            return;
        }

        StoreUpgradeSlot slot = FindSlot(upgradeSO);
        if (slot != null)
            slot.RefreshLevelDisplay();
    }
}
