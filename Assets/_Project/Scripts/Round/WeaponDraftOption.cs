using UnityEngine;

public class WeaponDraftOption : IDraftOption
{
    readonly WeaponDataSO data;
    readonly IWeapon weapon;

    public WeaponDraftOption(WeaponDataSO data, IWeapon weapon)
    {
        this.data = data;
        this.weapon = weapon;
    }

    public Sprite Icon => data.WeaponIcon;
    public string DisplayName => data.WeaponName;
    public Tier Tier => data.WeaponTier;
    public int CurrentLevel => weapon.CurrentLevel;
    public int NextLevel => CurrentLevel + 1;

    public void Select() => weapon.ApplyLevel(weapon.CurrentLevel + 1);

    public string Description
    {
        get
        {
            string description = "";

            if (data.AttackDamagePerLevel > 0)
            {
                float dmgFrom = data.AttackDamagePerLevel * (CurrentLevel - 1) * 100f;
                float dmgTo = data.AttackDamagePerLevel * (NextLevel - 1) * 100f;
                description += $"+{DescriptionFormat.PercentRange(dmgFrom, dmgTo)} Damage";
            }

            if (data.AttackSpeedPerLevel > 0)
            {
                float spdFrom = data.AttackSpeedPerLevel * (CurrentLevel - 1) * 100f;
                float spdTo = data.AttackSpeedPerLevel * (NextLevel - 1) * 100f;
                if (description.Length > 0) description += "\n";
                description += $"+{DescriptionFormat.PercentRange(spdFrom, spdTo)} Attack Speed";
            }

            if (data.KnockbackForcePerLevel > 0)
            {
                float knockFrom = data.KnockbackForcePerLevel * (CurrentLevel - 1) * 100f;
                float knockTo = data.KnockbackForcePerLevel * (NextLevel - 1) * 100f;
                if (description.Length > 0) description += "\n";
                description += $"+{DescriptionFormat.PercentRange(knockFrom, knockTo)} Knockback";
            }

            return description;
        }
    }

    public bool ConsumesRound => true;
}
