using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreUpgradeManager : MonoBehaviour
{
    [SerializeField] MainMenuManager menuManager;

    [SerializeField] Transform contentParent;
    [SerializeField] GameObject columnPrefab;
    [SerializeField] StoreUpgradeDBSO upgrades;
    [SerializeField] SoundPlayer uiClickP;
    [SerializeField] SoundPlayer uiSelectP;
    [SerializeField] SoundPlayer uiNegativeP;

    [SerializeField] GameObject upgradeBtn;
    [SerializeField] GameObject refundBtn;
    [SerializeField] GameObject detailPanel;
    [SerializeField] GameObject costPanel;
    [SerializeField] TextMeshProUGUI detailName;
    [SerializeField] TextMeshProUGUI detailDescription;
    [SerializeField] TextMeshProUGUI detailLevel;
    [SerializeField] TextMeshProUGUI detailCost;
    [SerializeField] Image detailIcon;

    StoreUpgradeSO currentUpgrade;
    readonly List<StoreUpgradeSlot> upgradeSlots = new();

    SaveDataManager Manager => SaveDataManager.Instance;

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

        detailPanel.SetActive(false);
    }

    public void OnSlotSelected(StoreUpgradeSO upgradeSO)
    {
        if (upgradeSO == null) return;
        uiClickP.Play();

        string msg = Manager.Upgrades.TryPurchase(upgradeSO, Manager.Currency);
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
        uiNegativeP.Play();
        menuManager.SetInteractableConstantButtons(false);

        currentUpgrade = upgradeSO;
        int currentLvl = Manager.Upgrades.GetUpgradeLevel(upgradeSO);
        bool maxLvl = currentLvl >= upgradeSO.MaxLevel;

        costPanel.SetActive(!maxLvl);
        upgradeBtn.SetActive(!maxLvl);
        refundBtn.SetActive(currentLvl > 0);

        detailPanel.SetActive(true);
        detailName.SetText(upgradeSO.DisplayName);
        detailDescription.SetText(upgradeSO.BuildDynamicDescription(currentLvl));
        detailCost.SetText(maxLvl ? "" : upgradeSO.GetCostForLevel(currentLvl).ToString());
        detailLevel.SetText($"Level\n{currentLvl}");
        detailIcon.sprite = upgradeSO.Icon;
    }

    public void CloseDetails()
    {
        menuManager.SetInteractableConstantButtons(true);
        detailPanel.SetActive(false);
        //currentUpgrade = null;
    }

    public void TryUpgrade()
    {
        string msg = Manager.Upgrades.TryPurchase(currentUpgrade, Manager.Currency);
        if (!msg.Equals(""))
        {
            // TODO: feedback for failed purchase (not enough gold / already max level).
            Debug.Log($"Can't buy upgrade: {msg}");
            return;
        }

        StoreUpgradeSlot slot = FindSlot(currentUpgrade);
        if (slot == null)
            Debug.LogWarning("Slot seems to be null");
        else
            slot.RefreshLevelDisplay();

        int currentLvl = Manager.Upgrades.GetUpgradeLevel(currentUpgrade);
        bool maxLvl = currentLvl >= currentUpgrade.MaxLevel;

        costPanel.SetActive(!maxLvl);
        upgradeBtn.SetActive(!maxLvl);
        refundBtn.SetActive(currentLvl > 0);

        detailDescription.SetText(currentUpgrade.BuildDynamicDescription(currentLvl));
        detailCost.SetText(maxLvl ? "" : currentUpgrade.GetCostForLevel(currentLvl).ToString());
        detailLevel.SetText($"Level\n{currentLvl}");
    }

    public void TryRefundUpgrade()
    {
        string msg = Manager.Upgrades.TryRefund(currentUpgrade, Manager.Currency);
        if (!msg.Equals(""))
        {
            // TODO: feedback for failed refund (nothing to refund).
            Debug.Log($"Can't refund upgrade: {msg}");
            return;
        }

        CloseDetails();

        StoreUpgradeSlot slot = FindSlot(currentUpgrade);
        if (slot == null)
            Debug.LogWarning("Slot seems to be null");
        else
            slot.RefreshLevelDisplay();
    }
}
