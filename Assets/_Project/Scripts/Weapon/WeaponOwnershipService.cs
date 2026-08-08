using System.Collections.Generic;
using UnityEngine;

public static class WeaponOwnershipService
{
    static readonly Dictionary<WeaponDataSO, int> ownedLevels = new();

    public static bool IsOwned(WeaponDataSO weapon) => ownedLevels.ContainsKey(weapon);

    public static int GetLevel(WeaponDataSO weapon)
    {
        return ownedLevels.TryGetValue(weapon, out int level) ? level : 0;
    }

    public static void GrantOwnership(WeaponDataSO weapon)
    {
        if (!ownedLevels.ContainsKey(weapon))
            ownedLevels[weapon] = 1;
    }

    public static void AddDuplicate(WeaponDataSO weapon)
    {
        if (!IsOwned(weapon))
        {
            GrantOwnership(weapon);
            return;
        }

        int current = ownedLevels[weapon];
        int maxLevel = weapon.MaxLevel;
        ownedLevels[weapon] = Mathf.Min(current + 1, maxLevel);
    }
}
