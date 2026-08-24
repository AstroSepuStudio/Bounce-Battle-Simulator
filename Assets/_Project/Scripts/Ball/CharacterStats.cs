using System;
using UnityEngine;

[Serializable]
public class CharacterStats
{
    [Header("Survivability")]
    public float MaxHP = 0;
    public float Armor = 0f;
    public float BlockChance = 0f;
    public float FireResistance = 0f;
    public float IceResistance = 0f;
    public float ElectricResistance = 0f;
    public float WaterResistance = 0f;
    public float DamageTakenMultiplier = 0f;

    [Header("Attack")]
    public float AttackDamage = 0f;
    public float KnockbackForce = 0f;
    public float AttackSpeed = 0f;
    public float DOTMultiplier = 0f;
    public float MeleeDmgMultiplier = 0f;
    public float RangedDmgMultiplier = 0f;
    public float SpellDmgMultiplier = 0f;
    public float WallDmgMultiplier = 0f;
    public float CritChance = 0f;
    public float CritDamageMultiplier = 0f;
    public float LifeSteal = 0f;

    [Header("Utility")]
    public float Haste = 0f;
    public float GoldGainMultiplier = 0f;

    [Header("Recovery")]
    public float HealPercentOnMobClear = 0f;
    public float HealPercentOnBossClear = 0f;

    [Header("Physical")]
    public float MassMultiplier = 0f;
    public bool KnockbackImmune = false;

    [Header("Stat Up")]
    public float AttackDamageMultiplier = 0f;
    public float AttackSpeedMultiplier = 0f;
    public float KnockbackForceMultiplier = 0f;
    public float MaxHPMultiplier = 0f;
    public float CruiseSpeedMultiplier = 0f;

    [Header("Movement")]
    public float CruiseSpeed = 0f;
    public float DamagePerSpeedUnit = 0f;
    public float BounceSpeedLoss = 0f;
    public float SpeedRecoveryRate = 0f;
    public float MinVulnerabilityDuration = 0f;
    public float MaxVulnerabilityDuration = 0f;
    public float VulnerabilityReferenceSpeed = 0f;
    public float RelaxSpeedTolerance = 0f;

    public float EffectiveAttackDamage => AttackDamage * AttackDamageMultiplier;
    public float EffectiveAttackSpeed => AttackSpeed * AttackSpeedMultiplier;
    public float EffectiveKnockbackForce => KnockbackForce * KnockbackForceMultiplier;
    public float EffectiveMaxHP => MaxHP * MaxHPMultiplier;
    public float EffectiveCruiseSpeed => CruiseSpeed * CruiseSpeedMultiplier;
    public float CooldownReductionPercent => Haste / (100f + Haste);

    public float MitigateDamage(DamageElement element, float rawDamage)
    {
        float resistance = element switch
        {
            DamageElement.Fire => FireResistance,
            DamageElement.Ice => IceResistance,
            DamageElement.Electric => ElectricResistance,
            DamageElement.Water => WaterResistance,
            DamageElement.Physical => Armor,
            _ => 0f
        };

        float resDmg = rawDamage * (100f / (100f + resistance));
        return resDmg * DamageTakenMultiplier;
    }

    public float GetEffectiveDamage(HitSourceType type, float rawDamage)
    {
        float multiplier = type switch
        {
            HitSourceType.Melee => MeleeDmgMultiplier,
            HitSourceType.Ranged => RangedDmgMultiplier,
            HitSourceType.WallImpact => WallDmgMultiplier,
            HitSourceType.Spell => SpellDmgMultiplier,
            HitSourceType.DOT => DOTMultiplier,
            _ => 1f
        };
        return rawDamage * multiplier;
    }

    public CharacterStats Clone() => (CharacterStats)MemberwiseClone();

    public void AddFrom(CharacterStats other)
    {
        if (other == null) return;

        MaxHP += other.MaxHP;
        Armor += other.Armor;
        BlockChance += other.BlockChance;
        FireResistance += other.FireResistance;
        IceResistance += other.IceResistance;
        ElectricResistance += other.ElectricResistance;
        WaterResistance += other.WaterResistance;

        AttackDamage += other.AttackDamage;
        KnockbackForce += other.KnockbackForce;
        AttackSpeed += other.AttackSpeed;
        DOTMultiplier += other.DOTMultiplier;
        MeleeDmgMultiplier += other.MeleeDmgMultiplier;
        RangedDmgMultiplier += other.RangedDmgMultiplier;
        SpellDmgMultiplier += other.SpellDmgMultiplier;
        WallDmgMultiplier += other.WallDmgMultiplier;
        CritChance += other.CritChance;
        CritDamageMultiplier += other.CritDamageMultiplier;
        LifeSteal += other.LifeSteal;

        Haste += other.Haste;

        HealPercentOnMobClear += other.HealPercentOnMobClear;
        HealPercentOnBossClear += other.HealPercentOnBossClear;

        MassMultiplier += other.MassMultiplier;

        AttackDamageMultiplier += other.AttackDamageMultiplier;
        AttackSpeedMultiplier += other.AttackSpeedMultiplier;
        KnockbackForceMultiplier += other.KnockbackForceMultiplier;
        MaxHPMultiplier += other.MaxHPMultiplier;
        CruiseSpeedMultiplier += other.CruiseSpeedMultiplier;

        CruiseSpeed += other.CruiseSpeed;
        DamagePerSpeedUnit += other.DamagePerSpeedUnit;
        BounceSpeedLoss += other.BounceSpeedLoss;
        SpeedRecoveryRate += other.SpeedRecoveryRate;
    }
}
