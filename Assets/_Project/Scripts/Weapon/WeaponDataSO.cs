using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Weapon Data", fileName = "Weapon")]
public class WeaponDataSO : ScriptableObject, ICostItem
{
    public string WeaponID;
    public string WeaponName = "Weapon";
    [TextArea] public string Description = "Weapon description";
    public Sprite WeaponIcon;
    public Tier WeaponTier = Tier.Copper;
    public GameObject WeaponPrefab;
    public CharacterStats BaseStats = new();
    public int WeaponCost = 5;
    public int MaxLevel = 10;

    [Header("Per Level Scaling (multiplier)")]
    public float AttackDamagePerLevel = 0f;
    public float KnockbackForcePerLevel = 0f;
    public float AttackSpeedPerLevel = 0f;

    public ItemTag Tags = ItemTag.Physical | ItemTag.Melee;
    public DamageElement Element = DamageElement.Physical;

    public int Cost => WeaponCost;
}
