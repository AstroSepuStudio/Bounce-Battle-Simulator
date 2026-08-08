using UnityEngine;

public class SpellDraftOption : IDraftOption
{
    readonly SpellDataSO data;
    readonly SpellInventory inventory;

    public Sprite Icon => data.Icon;
    public string DisplayName => data.SpellName;
    public Tier Tier => data.Tier;
    public int CurrentLevel { get; }
    public int NextLevel { get; }

    public SpellDraftOption(SpellDataSO data, SpellInventory inventory)
    {
        this.data = data;
        this.inventory = inventory;
        CurrentLevel = inventory.GetLevel(data);
        NextLevel = CurrentLevel + 1;
    }

    public string Description => data.SpellPrefab.GetComponent<SpellSkill>().BuildDescription(CurrentLevel, NextLevel);

    public bool ConsumesRound => true;

    public void Select() => inventory.LevelUp(data, NextLevel);
}
