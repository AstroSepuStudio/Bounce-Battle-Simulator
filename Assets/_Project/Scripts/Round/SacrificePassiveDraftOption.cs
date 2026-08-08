using UnityEngine;

public class SacrificePassiveDraftOption : IDraftOption
{
    readonly PassiveSkill skill;
    readonly PassiveInventory inventory;
    readonly UpgradeSelectionManager manager;

    public Sprite Icon => skill.Data.Icon;
    public string DisplayName => skill.Data.PassiveName;
    public string Description => skill.BuildDescription(0, skill.CurrentLevel);
    public Tier Tier => skill.Data.Tier;
    public int CurrentLevel => skill.CurrentLevel;
    public int NextLevel => 0;
    public bool ConsumesRound => false;

    public SacrificePassiveDraftOption(PassiveSkill skill, PassiveInventory inventory, UpgradeSelectionManager manager)
    {
        this.skill = skill;
        this.inventory = inventory;
        this.manager = manager;
    }

    public void Select()
    {
        var sacrificedData = skill.Data;
        inventory.Unequip(sacrificedData);
        var results = manager.GrantRandomLevelUps(2, sacrificedData);
        manager.ShowSacrificeResults(results);
    }
}
