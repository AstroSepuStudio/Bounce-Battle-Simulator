using System;
using System.Collections.Generic;

public class GachaModule
{
    readonly SaveData data;
    readonly Action save;
    readonly WeaponDBSO weaponDB;
    readonly CurrencyModule currency;
    readonly WeaponModule weapons;

    readonly int pullCostDiamonds;
    readonly int pityThreshold;
    readonly int copperEssenceValue;
    readonly int diamondEssenceValue;
    readonly int cosmicEssenceValue;

    public event Action<int> OnPityChanged;
    public event Action OnFreePull;

    public int Pity => data.PullPityCounter;
    public int PityThreshold => pityThreshold;

    public bool EnoughForTenPull => currency.Diamonds >= pullCostDiamonds * 10;

    public GachaModule(SaveData data, Action save, WeaponDBSO weaponDB, CurrencyModule currency, WeaponModule weapons,
        int pullCostDiamonds, int pityThreshold, int copperEssenceValue, int diamondEssenceValue, int cosmicEssenceValue)
    {
        this.data = data;
        this.save = save;
        this.weaponDB = weaponDB;
        this.currency = currency;
        this.weapons = weapons;
        this.pullCostDiamonds = pullCostDiamonds;
        this.pityThreshold = pityThreshold;
        this.copperEssenceValue = copperEssenceValue;
        this.diamondEssenceValue = diamondEssenceValue;
        this.cosmicEssenceValue = cosmicEssenceValue;
    }

    public void GrantFreePull() => OnFreePull?.Invoke();

    public string TryPull(out GachaPullResult result, bool ignorePrice = false)
    {
        result = default;

        if (weaponDB == null || weaponDB.Weapons == null || weaponDB.Weapons.Length == 0)
            return "No weapons configured in the gacha pool.";

        if (!ignorePrice && currency.Diamonds < pullCostDiamonds)
            return "Not enough Diamonds.";

        if (!ignorePrice) currency.ApplyDiamondsDelta(-pullCostDiamonds);

        bool pityGuaranteed = data.PullPityCounter >= pityThreshold - 1;
        Tier rolledTier = pityGuaranteed ? Tier.Cosmic : RollWeightedTier();

        WeaponDataSO weapon = PickRandomWeaponOfTier(rolledTier);
        if (weapon == null)
        {
            weapon = weaponDB.Weapons[UnityEngine.Random.Range(0, weaponDB.Weapons.Length)];
            rolledTier = weapon.WeaponTier;
        }

        bool wasNew = !weapons.IsUnlocked(weapon);
        bool leveledUp = false;
        bool convertedToEssence = false;
        int essenceGained = 0;
        int newLevel;

        if (wasNew)
        {
            weapons.AddInternal(weapon);
            newLevel = 1;
        }
        else
        {
            var entry = weapons.FindEntry(weapon.WeaponID);
            if (entry.Level < weapon.MaxLevel)
            {
                entry.Level++;
                leveledUp = true;
                newLevel = entry.Level;
            }
            else
            {
                essenceGained = GetEssenceValue(weapon.WeaponTier);
                currency.ApplyEssenceDelta(essenceGained);
                convertedToEssence = true;
                newLevel = entry.Level;
            }
        }

        if (rolledTier == Tier.Cosmic)
            data.PullPityCounter = 0;
        else
            data.PullPityCounter++;

        if (!ignorePrice) currency.RaiseDiamondsChanged();
        currency.RaiseEssenceChanged();
        weapons.RaiseWeaponsChanged();
        OnPityChanged?.Invoke(data.PullPityCounter);

        save();

        result = new GachaPullResult(weapon, rolledTier, wasNew, leveledUp, newLevel, convertedToEssence, essenceGained, pityGuaranteed);
        return "";
    }

    Tier RollWeightedTier()
    {
        float copperW = TierUtility.GetTierWeight(Tier.Copper);
        float diamondW = TierUtility.GetTierWeight(Tier.Diamond);
        float cosmicW = TierUtility.GetTierWeight(Tier.Cosmic);
        float total = copperW + diamondW + cosmicW;

        float roll = UnityEngine.Random.Range(0f, total);
        if (roll <= copperW) return Tier.Copper;
        if (roll <= copperW + diamondW) return Tier.Diamond;
        return Tier.Cosmic;
    }

    WeaponDataSO PickRandomWeaponOfTier(Tier tier)
    {
        List<WeaponDataSO> matching = new();
        foreach (var w in weaponDB.Weapons)
            if (w != null && w.WeaponTier == tier)
                matching.Add(w);

        return matching.Count == 0 ? null : matching[UnityEngine.Random.Range(0, matching.Count)];
    }

    int GetEssenceValue(Tier tier)
    {
        return tier switch
        {
            Tier.Copper => copperEssenceValue,
            Tier.Diamond => diamondEssenceValue,
            Tier.Cosmic => cosmicEssenceValue,
            _ => 0
        };
    }
}
