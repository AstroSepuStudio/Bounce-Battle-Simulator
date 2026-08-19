using UnityEngine;
using static CharacterStatsFieldApplier;

[CreateAssetMenu(fileName = "StoreUpgrade", menuName = "Store/Upgrade")]
public class StoreUpgradeSO : ScriptableObject
{
    [Header("Identity")]
    public string UpgradeID;
    public string DisplayName;
    [TextArea] public string Description;
    public Sprite Icon;

    [Header("Effect")]
    public StatField Field;
    public float AmountPerLevel = 1f;
    public int MaxLevel = 10;

    [Header("Cost")]
    public int BaseCost = 100;
    public float CostGrowthPerLevel = 1.15f;

    public int GetCostForLevel(int currentLevel)
    {
        return Mathf.RoundToInt(BaseCost * Mathf.Pow(CostGrowthPerLevel, currentLevel));
    }
}
