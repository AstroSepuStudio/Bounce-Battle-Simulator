using UnityEngine;

public class PlayerLoadout : MonoBehaviour
{
    [SerializeField] Transform weaponAnchor;
    [SerializeField] BallHealth ballHealth;
    [SerializeField] UpgradeSelectionManager upgradeManager;

    [SerializeField] WeaponDataSO defaultWeapon;

    void Start()
    {
        WeaponDataSO weapon = GameSession.SelectedWeapon != null ?
            GameSession.SelectedWeapon : defaultWeapon;

        if (weapon == null || weapon.weaponPrefab == null)
        {
            Debug.LogWarning("No weapon selected or weapon prefab missing.", this);
            return;
        }

        int startLevel = Mathf.Max(1, WeaponOwnershipService.GetLevel(weapon));

        CharacterStats runtimeStats = weapon.baseStats.Clone();
        ballHealth.InitializeFromWeaponData(runtimeStats);

        GameObject instance = Instantiate(weapon.weaponPrefab, weaponAnchor.position, weaponAnchor.rotation, weaponAnchor);
        if (!instance.TryGetComponent(out IWeapon weaponInstance))
        {
            Debug.LogError($"Weapon prefab '{weapon.weaponPrefab.name}' has no IWeapon component.", instance);
            return;
        }

        weaponInstance.Initialize(weapon, runtimeStats, gameObject, startLevel);
        upgradeManager.SetWeapon(weaponInstance, weapon);
    }
}
