using UnityEngine;

[RequireComponent(typeof(BallHealth))]
public class EnemyLoadout : MonoBehaviour
{
    [SerializeField] Transform weaponAnchor;
    [SerializeField] BallHealth ballHealth;
    [SerializeField] WeaponDataSO defaultWeapon;

    GameObject currentWeaponInstance;

    void Awake()
    {
        if (ballHealth == null)
            ballHealth = GetComponent<BallHealth>();
    }

    public void InitializeBoss(int level, float hpMultiplier)
    {
        Equip(defaultWeapon, level, hpMultiplier);
    }

    public void Equip(WeaponDataSO weapon, int level, float hpMultiplier)
    {
        if (weapon == null)
        {
            Debug.LogWarning("[EnemyLoadout] Equip called with null WeaponDataSO.", this);
            return;
        }

        if (currentWeaponInstance != null)
        {
            Destroy(currentWeaponInstance);
            currentWeaponInstance = null;
        }

        CharacterStats runtimeStats = weapon.BaseStats.Clone();
        runtimeStats.MaxHPMultiplier *= hpMultiplier;
        ballHealth.InitializeFromWeaponData(runtimeStats);

        Debug.Log($"[EnemyLoadout] {gameObject.name} equipping {weapon.WeaponName} at Lv.{level}, HP x{hpMultiplier:0.00} -> EffectiveMaxHP={runtimeStats.EffectiveMaxHP:0}", this);

        if (weapon.WeaponPrefab == null)
        {
            Debug.LogError($"[EnemyLoadout] {weapon.WeaponName} has no weaponPrefab assigned.", this);
            return;
        }

        currentWeaponInstance = Instantiate(weapon.WeaponPrefab, weaponAnchor.position, weaponAnchor.rotation, weaponAnchor);

        if (!currentWeaponInstance.TryGetComponent(out IWeapon weaponInstance))
        {
            Debug.LogError($"[EnemyLoadout] Instantiated prefab '{weapon.WeaponPrefab.name}' has no IWeapon component.", currentWeaponInstance);
            return;
        }

        weaponInstance.Initialize(weapon, runtimeStats, ballHealth, level);
        Debug.Log($"[EnemyLoadout] {gameObject.name} weapon initialized — actual CurrentLevel={weaponInstance.CurrentLevel}", this);
    }

    public void UnequipToBase(CharacterStats fallbackStats, float hpMultiplier)
    {
        if (currentWeaponInstance != null)
        {
            Destroy(currentWeaponInstance);
            currentWeaponInstance = null;
        }

        CharacterStats runtimeStats = fallbackStats.Clone();
        runtimeStats.MaxHPMultiplier *= hpMultiplier;
        ballHealth.InitializeFromWeaponData(runtimeStats);

        Debug.Log($"[EnemyLoadout] {gameObject.name} unequipped to base, HP x{hpMultiplier:0.00} -> EffectiveMaxHP={runtimeStats.EffectiveMaxHP:0}", this);
    }
}
