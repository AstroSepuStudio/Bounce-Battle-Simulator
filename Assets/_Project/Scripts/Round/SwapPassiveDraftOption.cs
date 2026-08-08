using System;
using Unity.VisualScripting;
using UnityEngine;

public class SwapPassiveDraftOption : IDraftOption
{
    readonly PassiveSkill skill;
    readonly PassiveInventory inventory;
    readonly Action onSwapped;

    public Sprite Icon => skill.Data.Icon;
    public string DisplayName => skill.Data.PassiveName;
    public string Description => skill.BuildDescription(0, skill.CurrentLevel);
    public Tier Tier => skill.Data.Tier;
    public int CurrentLevel => skill.CurrentLevel;
    public int NextLevel => 0;
    public bool ConsumesRound => false;

    public SwapPassiveDraftOption(PassiveSkill skill, PassiveInventory inventory, Action onSwapped)
    {
        this.skill = skill;
        this.inventory = inventory;
        this.onSwapped = onSwapped;
    }

    public void Select()
    {
        inventory.Unequip(skill.Data);
        onSwapped?.Invoke();
    }
}
