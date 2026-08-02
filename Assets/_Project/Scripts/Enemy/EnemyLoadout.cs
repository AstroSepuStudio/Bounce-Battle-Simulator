using UnityEngine;

[RequireComponent(typeof(BallHealth))]
public class EnemyLoadout : MonoBehaviour
{
    [SerializeField] Transform weaponAnchor;
    [SerializeField] BallHealth ballHealth;
    GameObject currentWeaponInstance;

    void Awake()
    {
        if (ballHealth == null)
            ballHealth = GetComponent<BallHealth>();
    }

    public void Equip(WeaponDataSO weapon)
    {
        if (currentWeaponInstance != null)
            Destroy(currentWeaponInstance);

        CharacterStats runtimeStats = weapon.baseStats.Clone();
        ballHealth.InitializeFromWeaponData(runtimeStats);

        currentWeaponInstance = Instantiate(weapon.weaponPrefab, weaponAnchor.position, weaponAnchor.rotation, weaponAnchor);
        if (currentWeaponInstance.TryGetComponent(out IWeapon weaponInstance))
            weaponInstance.Initialize(weapon, runtimeStats, gameObject);
    }

    public void UnequipToBase(CharacterStats fallbackStats)
    {
        if (currentWeaponInstance != null)
        {
            Destroy(currentWeaponInstance);
            currentWeaponInstance = null;
        }
        ballHealth.InitializeFromWeaponData(fallbackStats.Clone());
    }
}
