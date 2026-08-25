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
    public bool percentage = false;

    [Header("Cost")]
    public int BaseCost = 100;
    public float CostGrowthPerLevel = 1.15f;

    float CheckValue(float value) => percentage ? value * 100 : value;

    public int GetCostForLevel(int currentLevel)
    {
        return Mathf.RoundToInt(BaseCost * Mathf.Pow(CostGrowthPerLevel, currentLevel));
    }

    public string GetValueRangeText(int currentLevel)
    {
        float currentValue = AmountPerLevel * currentLevel;

        if (currentLevel == 0)
            return null;

        if (currentLevel >= MaxLevel)
            return DescriptionFormat.ValueRange(0f, CheckValue(currentValue));

        float nextValue = AmountPerLevel * (currentLevel + 1);
        return DescriptionFormat.ValueRange(CheckValue(currentValue), CheckValue(nextValue));
    }

    public string BuildDynamicDescription(int currentLevel)
    {
        string[] pair = Description.Split("[");
        string[] pair2 = pair[1].Split("]");
        string description = pair[0];

        string value = GetValueRangeText(currentLevel);
        if (value == null) description += pair2[0];
        else description += value;

        description += pair2[1];

        return description;
    }
}
