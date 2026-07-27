using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Weapon Data", fileName = "Weapon")]
public class WeaponDataSO : ScriptableObject, ICostItem
{
    public string weaponName = "Weapon";
    public Sprite weaponIcon;
    public Tier weaponTier = Tier.Copper;
    public GameObject weaponPrefab;
    public CharacterStats baseStats = new();
    public int weaponCost = 5;

    public int Cost => weaponCost;
}
