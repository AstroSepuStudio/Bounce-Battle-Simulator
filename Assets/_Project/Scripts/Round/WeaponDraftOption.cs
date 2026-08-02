using Unity.VisualScripting;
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
    public string Description => data.description;
    public Tier Tier => data.weaponTier;
    public int CurrentLevel => weapon.CurrentLevel;
    public int NextLevel => CurrentLevel + 1;

    public void Select() => weapon.ApplyLevel(weapon.CurrentLevel + 1);
}
