using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Weapon DB", fileName = "WeaponDB")]
public class WeaponDBSO : ScriptableObject
{
    public WeaponDataSO[] Weapons;
}
