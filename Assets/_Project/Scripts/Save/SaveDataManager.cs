using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int Version = 1;
    public int Gold;
    public int Level = 1;
    public string SelectedWeapon = "";
    public float CurrentXP;
    public List<UpgradeLevelEntry> UpgradeLevels = new List<UpgradeLevelEntry>();
}

[Serializable]
public class UpgradeLevelEntry
{
    public string UpgradeID;
    public int Level;
}

public class SaveDataManager : MonoBehaviour
{
    public static SaveDataManager Instance { get; private set; }

    [SerializeField] StoreUpgradeDBSO allUpgrades;

    public event Action OnDataLoaded;
    public event Action OnDataSaved;
    public event Action<int> OnGoldChanged;
    public event Action OnAdditionalStatsChanged;
    public event Action<int> OnLevelUp;
    public event Action<int, float, float> OnExperienceChanged;

    SaveData data;
    CharacterStats additionalStats = new CharacterStats();

    string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public int Gold => data.Gold;
    public int Level => data.Level;
    public float CurrentXP => data.CurrentXP;
    public string SelectedWeapon => data.SelectedWeapon;
    public CharacterStats AdditionalStats => additionalStats;
    public float RequiredXPForLevel(int level) => 1000f * Mathf.Pow(level, 1.5f);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public void Load()
    {
        if (File.Exists(SavePath))
        {
            try
            {
                string json = File.ReadAllText(SavePath);
                data = JsonUtility.FromJson<SaveData>(json);
                data ??= new SaveData();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveDataManager] Failed to load save file, using defaults: {e.Message}");
                data = new SaveData();
            }
        }
        else
        {
            data = new SaveData();
        }

        RebuildAdditionalStats();
        OnDataLoaded?.Invoke();
    }

    public void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            string tempPath = SavePath + ".tmp";

            File.WriteAllText(tempPath, json);

            if (File.Exists(SavePath))
                File.Delete(SavePath);
            File.Move(tempPath, SavePath);

            OnDataSaved?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveDataManager] Failed to save: {e.Message}");
        }
    }

    void RebuildAdditionalStats()
    {
        additionalStats = new CharacterStats();
        ZeroOutDeltaBase(additionalStats);

        foreach (var entry in data.UpgradeLevels)
        {
            StoreUpgradeSO upgrade = FindUpgrade(entry.UpgradeID);
            if (upgrade == null) continue;

            for (int i = 0; i < entry.Level; i++)
                CharacterStatsFieldApplier.AddToField(additionalStats, upgrade.Field, upgrade.AmountPerLevel);
        }

        OnAdditionalStatsChanged?.Invoke();
    }

    void ZeroOutDeltaBase(CharacterStats stats)
    {
        stats.AttackSpeed = 0f;
        stats.CritDamageMultiplier = 0f;
        stats.MassMultiplier = 0f;
        stats.AttackDamageMultiplier = 0f;
        stats.AttackSpeedMultiplier = 0f;
        stats.KnockbackForceMultiplier = 0f;
        stats.MaxHPMultiplier = 0f;
        stats.CruiseSpeedMultiplier = 0f;
        stats.KnockbackForce = 0f;
        stats.CruiseSpeed = 0f;
    }

    public int GetUpgradeLevel(StoreUpgradeSO upgrade)
    {
        var entry = FindEntry(upgrade.UpgradeID);
        return entry?.Level ?? 0;
    }

    public int GetUpgradeCost(StoreUpgradeSO upgrade)
    {
        return upgrade.GetCostForLevel(GetUpgradeLevel(upgrade));
    }

    public string TryPurchaseUpgrade(StoreUpgradeSO upgrade)
    {
        if (upgrade == null) return "Given upgrade is a null reference.";

        int currentLevel = GetUpgradeLevel(upgrade);
        if (currentLevel >= upgrade.MaxLevel) return "The upgrade is already max level, hold to refund.";

        int cost = upgrade.GetCostForLevel(currentLevel);
        if (data.Gold < cost) return "Not enough gold.";

        data.Gold -= cost;
        OnGoldChanged?.Invoke(data.Gold);

        var entry = FindEntry(upgrade.UpgradeID);
        if (entry == null)
        {
            entry = new UpgradeLevelEntry { UpgradeID = upgrade.UpgradeID, Level = 0 };
            data.UpgradeLevels.Add(entry);
        }
        entry.Level++;

        CharacterStatsFieldApplier.AddToField(additionalStats, upgrade.Field, upgrade.AmountPerLevel);
        OnAdditionalStatsChanged?.Invoke();

        Save();
        return "";
    }

    public string TryRefundUpgrade(StoreUpgradeSO upgrade)
    {
        if (upgrade == null) return "Given upgrade is a null reference.";

        var entry = FindEntry(upgrade.UpgradeID);
        int currentLevel = entry?.Level ?? 0;
        if (currentLevel <= 0) return "The upgrade has no levels to refund.";

        int totalRefund = 0;
        for (int i = 0; i < currentLevel; i++)
            totalRefund += upgrade.GetCostForLevel(i);

        data.Gold += totalRefund;
        OnGoldChanged?.Invoke(data.Gold);

        CharacterStatsFieldApplier.AddToField(additionalStats, upgrade.Field, -upgrade.AmountPerLevel * currentLevel);
        OnAdditionalStatsChanged?.Invoke();

        data.UpgradeLevels.Remove(entry);

        Save();
        return "";
    }

    public void AddExperience(float amount)
    {
        if (amount <= 0f) return;

        data.CurrentXP += amount;

        while (data.CurrentXP >= RequiredXPForLevel(data.Level + 1))
        {
            data.CurrentXP -= RequiredXPForLevel(data.Level + 1);
            data.Level++;
            OnLevelUp?.Invoke(data.Level);
        }

        OnExperienceChanged?.Invoke(data.Level, data.CurrentXP, RequiredXPForLevel(data.Level + 1));
        Save();
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;

        data.Gold += amount;
        OnGoldChanged?.Invoke(data.Gold);
        Save();
    }

    public bool TrySpendGold(int amount)
    {
        if (amount <= 0 || data.Gold < amount)
            return false;

        data.Gold -= amount;
        OnGoldChanged?.Invoke(data.Gold);
        Save();
        return true;
    }

    public void ChangeSelectedWeapon(string weapon)
    {
        if (weapon == null) return;
        if (data.SelectedWeapon.Equals(weapon)) return;

        data.SelectedWeapon = weapon;
        Save();
    }

    public void ResetSave()
    {
        data = new SaveData();
        RebuildAdditionalStats();
        Save();
        OnDataLoaded?.Invoke();
    }

    StoreUpgradeSO FindUpgrade(string id)
    {
        foreach (var u in allUpgrades.Upgrades)
            if (u != null && u.UpgradeID == id)
                return u;
        return null;
    }

    UpgradeLevelEntry FindEntry(string id)
    {
        foreach (var e in data.UpgradeLevels)
            if (e.UpgradeID == id)
                return e;
        return null;
    }
}

public static class CharacterStatsFieldApplier
{
    public enum StatField
    {
        MaxHP, Armor, BlockChance, FireResistance, IceResistance, ElectricResistance, WaterResistance,
        AttackDamage, KnockbackForce, AttackSpeed, DOTMultiplier, MeleeDmgMultiplier, RangedDmgMultiplier,
        SpellDmgMultiplier, WallDmgMultiplier, CritChance, CritDamageMultiplier, LifeSteal,
        Haste, HealPercentOnMobClear, HealPercentOnBossClear, MassMultiplier,
        AttackDamageMultiplier, AttackSpeedMultiplier, KnockbackForceMultiplier, MaxHPMultiplier, CruiseSpeedMultiplier,
        CruiseSpeed, DamagePerSpeedUnit, BounceSpeedLoss, SpeedRecoveryRate
    }

    public static void AddToField(CharacterStats stats, StatField field, float amount)
    {
        switch (field)
        {
            case StatField.MaxHP: stats.MaxHP += amount; break;
            case StatField.Armor: stats.Armor += amount; break;
            case StatField.BlockChance: stats.BlockChance += amount; break;
            case StatField.FireResistance: stats.FireResistance += amount; break;
            case StatField.IceResistance: stats.IceResistance += amount; break;
            case StatField.ElectricResistance: stats.ElectricResistance += amount; break;
            case StatField.WaterResistance: stats.WaterResistance += amount; break;
            case StatField.AttackDamage: stats.AttackDamage += amount; break;
            case StatField.KnockbackForce: stats.KnockbackForce += amount; break;
            case StatField.AttackSpeed: stats.AttackSpeed += amount; break;
            case StatField.DOTMultiplier: stats.DOTMultiplier += amount; break;
            case StatField.MeleeDmgMultiplier: stats.MeleeDmgMultiplier += amount; break;
            case StatField.RangedDmgMultiplier: stats.RangedDmgMultiplier += amount; break;
            case StatField.SpellDmgMultiplier: stats.SpellDmgMultiplier += amount; break;
            case StatField.WallDmgMultiplier: stats.WallDmgMultiplier += amount; break;
            case StatField.CritChance: stats.CritChance += amount; break;
            case StatField.CritDamageMultiplier: stats.CritDamageMultiplier += amount; break;
            case StatField.LifeSteal: stats.LifeSteal += amount; break;
            case StatField.Haste: stats.Haste += amount; break;
            case StatField.HealPercentOnMobClear: stats.HealPercentOnMobClear += amount; break;
            case StatField.HealPercentOnBossClear: stats.HealPercentOnBossClear += amount; break;
            case StatField.MassMultiplier: stats.MassMultiplier += amount; break;
            case StatField.AttackDamageMultiplier: stats.AttackDamageMultiplier += amount; break;
            case StatField.AttackSpeedMultiplier: stats.AttackSpeedMultiplier += amount; break;
            case StatField.KnockbackForceMultiplier: stats.KnockbackForceMultiplier += amount; break;
            case StatField.MaxHPMultiplier: stats.MaxHPMultiplier += amount; break;
            case StatField.CruiseSpeedMultiplier: stats.CruiseSpeedMultiplier += amount; break;
            case StatField.CruiseSpeed: stats.CruiseSpeed += amount; break;
            case StatField.DamagePerSpeedUnit: stats.DamagePerSpeedUnit += amount; break;
            case StatField.BounceSpeedLoss: stats.BounceSpeedLoss += amount; break;
            case StatField.SpeedRecoveryRate: stats.SpeedRecoveryRate += amount; break;
        }
    }
}
