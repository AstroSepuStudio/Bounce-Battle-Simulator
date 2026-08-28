using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreUpgradeSlot : MonoBehaviour
{
    [SerializeField] StoreUpgradeSO upgradeSO;
    [SerializeField] Image IconImg;
    [SerializeField] TextMeshProUGUI upgradeNameTxt;
    [SerializeField] CanvasGroup slotGroup;
    [SerializeField] LevelPointUI[] levelPoints;

    StoreUpgradeManager manager;

    public StoreUpgradeSO UpgradeSO => upgradeSO;

    public void OnSlotSelected()
    {
        manager.OnSlotSelected(upgradeSO);
    }

    public void OnSlotHold()
    {
        manager.OnSlotHold(upgradeSO);
    }

    public void SetData(StoreUpgradeManager manager, StoreUpgradeSO storeUpgradeSO)
    {
        slotGroup.alpha = 1;
        this.manager = manager;
        upgradeSO = storeUpgradeSO;
        IconImg.sprite = upgradeSO.Icon;
        upgradeNameTxt.SetText(upgradeSO.DisplayName);

        for (int i = 0; i < levelPoints.Length; i++)
        {
            if (i < storeUpgradeSO.MaxLevel)
                levelPoints[i].Show();
            else
                levelPoints[i].Hide();
        }

        RefreshLevelDisplay();
    }

    public void RefreshLevelDisplay()
    {
        int lv = SaveDataManager.Instance.Upgrades.GetUpgradeLevel(upgradeSO);

        for (int i = 0; i < upgradeSO.MaxLevel; i++)
        {
            if (i < lv)
                levelPoints[i].SetLevelPointEnabled(true);
            else
                levelPoints[i].SetLevelPointEnabled(false);
        }
    }
}
