using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Weapon Data", fileName = "Weapon")]
public class WeaponDataSO : ScriptableObject
{
    public string weaponName = "Weapong";
    public Sprite weaponIcon;
    public Tier weaponTier = Tier.Copper;
    public GameObject weaponPrefab;
}
