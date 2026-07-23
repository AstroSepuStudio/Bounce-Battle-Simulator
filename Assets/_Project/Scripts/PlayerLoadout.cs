using UnityEngine;

public class PlayerLoadout : MonoBehaviour
{
    [SerializeField] Transform weaponAnchor;

    void Start()
    {
        WeaponDataSO weapon = GameSession.SelectedWeapon;
        if (weapon == null || weapon.weaponPrefab == null)
        {
            Debug.LogWarning("No weapon selected or weapon prefab missing.", this);
            return;
        }

        Instantiate(weapon.weaponPrefab, weaponAnchor.position, weaponAnchor.rotation, weaponAnchor);
    }
}
