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

    public Sprite Icon => data.weaponIcon;
    public string DisplayName => data.weaponName;
    public Tier Tier => data.weaponTier;
    public int CurrentLevel => weapon.CurrentLevel;
    public int NextLevel => CurrentLevel + 1;

    public void Select() => weapon.ApplyLevel(weapon.CurrentLevel + 1);

    public string Description
    {
        get
        {
            string description = "";

            if (data.attackDamagePerLevel > 0)
            {
                float dmgFrom = data.attackDamagePerLevel * (CurrentLevel - 1) * 100f;
                float dmgTo = data.attackDamagePerLevel * (NextLevel - 1) * 100f;
                description += $"+{DescriptionFormat.PercentRange(dmgFrom, dmgTo)} Damage";
            }

            if (data.attackSpeedPerLevel > 0)
            {
                float spdFrom = data.attackSpeedPerLevel * (CurrentLevel - 1) * 100f;
                float spdTo = data.attackSpeedPerLevel * (NextLevel - 1) * 100f;
                if (description.Length > 0) description += "\n";
                description += $"+{DescriptionFormat.PercentRange(spdFrom, spdTo)} Attack Speed";
            }

            if (data.knockbackForcePerLevel > 0)
            {
                float knockFrom = data.knockbackForcePerLevel * (CurrentLevel - 1) * 100f;
                float knockTo = data.knockbackForcePerLevel * (NextLevel - 1) * 100f;
                if (description.Length > 0) description += "\n";
                description += $"+{DescriptionFormat.PercentRange(knockFrom, knockTo)} Knockback";
            }

            return description;
        }
    }
}
