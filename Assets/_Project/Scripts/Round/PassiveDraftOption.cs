using UnityEngine;

public class PassiveDraftOption : IDraftOption
{
    readonly PassiveDataSO data;
    readonly PassiveInventory inventory;

    public PassiveDraftOption(PassiveDataSO data, PassiveInventory inventory)
    {
        this.data = data;
        this.inventory = inventory;
    }

    public Sprite Icon => data.Icon;
    public string DisplayName => data.PassiveName;
    public string Description => data.PassivePrefab.BuildDescription(CurrentLevel, NextLevel);

    public Tier Tier => data.Tier;
    public int CurrentLevel => inventory.GetLevel(data);
    public int NextLevel => CurrentLevel + 1;

    public bool ConsumesRound => true;

    public void Select() => inventory.TryEquip(data);
}
