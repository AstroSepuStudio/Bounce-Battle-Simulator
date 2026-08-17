using System;
using UnityEngine;

[Serializable]
public class CharacterStats
{
    [Header("Survivability")]
    public float MaxHP = 100f;
    public float Armor = 0f;
    public float BlockChance = 0f;
    public float FireResistance = 0f;
    public float IceResistance = 0f;
    public float ElectricResistance = 0f;
    public float WaterResistance = 0f;

    [Header("Attack")]
    public float AttackDamage = 0f;
    public float KnockbackForce = 5f;
    public float AttackSpeed = 1f;
    public float DOTMultiplier = 1f;
    public float MeleeDmgMultiplier = 1f;
    public float RangedDmgMultiplier = 1f;
    public float SpellDmgMultiplier = 1f;
    public float WallDmgMultiplier = 1f;
    public float CritChance = 0f;
    public float CritDamageMultiplier = 1.5f;
    public float LifeSteal = 0f;

    [Header("Utility")]
    public float Haste = 0f;

    [Header("Recovery")]
    public float HealPercentOnMobClear = 0.10f;
    public float HealPercentOnBossClear = 0.20f;

    [Header("Physical")]
    public float MassMultiplier = 1f;
    public bool KnockbackImmune = false;

    [Header("Stat Up")]
    public float AttackDamageMultiplier = 1f;
    public float AttackSpeedMultiplier = 1f;
    public float KnockbackForceMultiplier = 1f;
    public float MaxHPMultiplier = 1f;
    public float CruiseSpeedMultiplier = 1f;

    [Header("Movement")]
    public float CruiseSpeed = 5f;
    public float DamagePerSpeedUnit = 2f;
    public float BounceSpeedLoss = 0.15f;
    public float SpeedRecoveryRate = 2f;
    public float MinVulnerabilityDuration = 0.15f;
    public float MaxVulnerabilityDuration = 1f;
    public float VulnerabilityReferenceSpeed = 15f;
    public float RelaxSpeedTolerance = 1.05f;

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

        return rawDamage * (100f / (100f + resistance));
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
}
