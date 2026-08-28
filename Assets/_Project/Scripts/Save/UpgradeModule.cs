using System;

public class UpgradeModule
{
    readonly SaveData data;
    readonly Action save;
    readonly StoreUpgradeDBSO upgradeDB;

    public event Action OnAdditionalStatsChanged;

    CharacterStats additionalStats = new();
    public CharacterStats AdditionalStats => additionalStats;

    public UpgradeModule(SaveData data, Action save, StoreUpgradeDBSO upgradeDB)
    {
        this.data = data;
        this.save = save;
        this.upgradeDB = upgradeDB;

        Rebuild();
    }

    public void Rebuild()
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

    public string TryPurchase(StoreUpgradeSO upgrade, CurrencyModule currency)
    {
        if (upgrade == null) return "Given upgrade is a null reference.";

        int currentLevel = GetUpgradeLevel(upgrade);
        if (currentLevel >= upgrade.MaxLevel) return "The upgrade is already max level, hold to refund.";

        int cost = upgrade.GetCostForLevel(currentLevel);
        if (!currency.TrySpendGold(cost)) return "Not enough gold.";

        var entry = FindEntry(upgrade.UpgradeID);
        if (entry == null)
        {
            entry = new UpgradeLevelEntry { UpgradeID = upgrade.UpgradeID, Level = 0 };
            data.UpgradeLevels.Add(entry);
        }
        entry.Level++;

        CharacterStatsFieldApplier.AddToField(additionalStats, upgrade.Field, upgrade.AmountPerLevel);
        OnAdditionalStatsChanged?.Invoke();

        save();
        return "";
    }

    public string TryRefund(StoreUpgradeSO upgrade, CurrencyModule currency)
    {
        if (upgrade == null) return "Given upgrade is a null reference.";

        var entry = FindEntry(upgrade.UpgradeID);
        int currentLevel = entry?.Level ?? 0;
        if (currentLevel <= 0) return "The upgrade has no levels to refund.";

        int totalRefund = 0;
        for (int i = 0; i < currentLevel; i++)
            totalRefund += upgrade.GetCostForLevel(i);

        currency.AddGold(totalRefund);

        CharacterStatsFieldApplier.AddToField(additionalStats, upgrade.Field, -upgrade.AmountPerLevel * currentLevel);
        OnAdditionalStatsChanged?.Invoke();

        data.UpgradeLevels.Remove(entry);

        save();
        return "";
    }

    StoreUpgradeSO FindUpgrade(string id)
    {
        if (upgradeDB == null) return null;
        foreach (var u in upgradeDB.Upgrades)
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
