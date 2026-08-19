using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Store Upgrade Database", fileName = "UpgradeDB")]
public class StoreUpgradeDBSO : ScriptableObject
{
    public StoreUpgradeSO[] Upgrades;
}
