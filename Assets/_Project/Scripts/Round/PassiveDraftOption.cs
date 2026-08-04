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

    public Sprite Icon => data.icon;
    public string DisplayName => data.passiveName;
    public string Description => data.passivePrefab.BuildDescription(CurrentLevel, NextLevel);

    public Tier Tier => data.tier;
    public int CurrentLevel => inventory.GetLevel(data);
    public int NextLevel => CurrentLevel + 1;

    public void Select() => inventory.TryEquip(data);
}
