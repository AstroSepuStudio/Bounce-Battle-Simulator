using System;

public class WeaponModule
{
    readonly SaveData data;
    readonly Action save;
    readonly WeaponDataSO[] defaultUnlocked;

    public event Action OnWeaponsChanged;

    public WeaponModule(SaveData data, Action save, WeaponDataSO[] defaultUnlocked)
    {
        this.data = data;
        this.save = save;
        this.defaultUnlocked = defaultUnlocked;

        EnsureDefaultsUnlocked();
    }

    public bool IsUnlocked(WeaponDataSO weapon)
    {
        return weapon != null && FindEntry(weapon.WeaponID) != null;
    }

    public int GetLevel(WeaponDataSO weapon)
    {
        if (weapon == null) return 0;
        var entry = FindEntry(weapon.WeaponID);
        return entry?.Level ?? 0;
    }

    public void Add(WeaponDataSO weapon)
    {
        if (AddInternal(weapon))
        {
            OnWeaponsChanged?.Invoke();
            save();
        }
    }

    internal bool AddInternal(WeaponDataSO weapon)
    {
        if (weapon == null || string.IsNullOrEmpty(weapon.WeaponID)) return false;
        if (FindEntry(weapon.WeaponID) != null) return false;

        data.WeaponLevels.Add(new WeaponLevelEntry { WeaponID = weapon.WeaponID, Level = 1 });
        return true;
    }

    internal WeaponLevelEntry FindEntry(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (var e in data.WeaponLevels)
            if (e.WeaponID == id)
                return e;
        return null;
    }

    internal void RaiseWeaponsChanged() => OnWeaponsChanged?.Invoke();

    public void EnsureDefaultsUnlocked()
    {
        if (defaultUnlocked == null) return;

        bool changed = false;
        foreach (var weapon in defaultUnlocked)
            if (AddInternal(weapon))
                changed = true;

        if (changed)
        {
            OnWeaponsChanged?.Invoke();
            save();
        }
    }
}
