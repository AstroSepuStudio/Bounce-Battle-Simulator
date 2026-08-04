using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Weapon Data", fileName = "Weapon")]
public class WeaponDataSO : ScriptableObject, ICostItem
{
    public string weaponName = "Weapon";
    public string description = "Weapon description";
    public Sprite weaponIcon;
    public Tier weaponTier = Tier.Copper;
    public GameObject weaponPrefab;
    public CharacterStats baseStats = new();
    public int weaponCost = 5;
    public int maxLevel = 10;

    [Header("Per Level Scaling (multiplier)")]
    public float attackDamagePerLevel = 0f;
    public float knockbackForcePerLevel = 0f;
    public float attackSpeedPerLevel = 0f;

    public int Cost => weaponCost;
}
