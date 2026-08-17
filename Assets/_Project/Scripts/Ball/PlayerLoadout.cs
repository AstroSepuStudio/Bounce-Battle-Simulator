using UnityEngine;

public class PlayerLoadout : MonoBehaviour
{
    [SerializeField] Transform weaponAnchor;
    [SerializeField] BallRig ball;
    [SerializeField] UpgradeSelectionManager upgradeManager;

    [SerializeField] WeaponDataSO defaultWeapon;

    public IWeapon CurrentWeapon { get; private set; }

    void Start()
    {
        WeaponDataSO weapon = GameSession.SelectedWeapon != null ?
            GameSession.SelectedWeapon : defaultWeapon;

        if (weapon == null || weapon.WeaponPrefab == null)
        {
            Debug.LogWarning("No weapon selected or weapon prefab missing.", this);
            return;
        }

        int startLevel = Mathf.Max(1, WeaponOwnershipService.GetLevel(weapon));

        CharacterStats runtimeStats = weapon.BaseStats.Clone();
        ball.Health.InitializeFromWeaponData(runtimeStats);

        GameObject instance = Instantiate(weapon.WeaponPrefab, weaponAnchor.position, weaponAnchor.rotation, weaponAnchor);
        if (!instance.TryGetComponent(out IWeapon weaponInstance))
        {
            Debug.LogError($"Weapon prefab '{weapon.WeaponPrefab.name}' has no IWeapon component.", instance);
            return;
        }

        weaponInstance.Initialize(weapon, runtimeStats, ball, startLevel);
        upgradeManager.SetWeapon(weaponInstance, weapon);

        CurrentWeapon = weaponInstance;
    }
}
