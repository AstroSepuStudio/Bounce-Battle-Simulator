using UnityEngine;

public class NewSpellDraftOption : IDraftOption
{
    readonly SpellDataSO data;
    readonly SpellInventory inventory;

    public Sprite Icon => data.Icon;
    public string DisplayName => data.SpellName;
    public Tier Tier => data.Tier;
    public int CurrentLevel => 0;
    public int NextLevel => 1;

    public NewSpellDraftOption(SpellDataSO data, SpellInventory inventory)
    {
        this.data = data;
        this.inventory = inventory;
    }

    public string Description => data.SpellPrefab.GetComponent<SpellSkill>().BuildDescription(0, 1);

    public bool ConsumesRound => true;

    public void Select() => inventory.EquipNew(data);
}
