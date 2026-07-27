using System;
using UnityEngine;

[Serializable]
public class CharacterStats
{
    [Header("Survivability")]
    public float MaxHP = 100f;
    public float CruiseSpeed = 5f;
    public float DamagePerSpeedUnit = 2f;
    public float BounceSpeedLoss = 0.15f;
    public float SpeedRecoveryRate = 2f;
    public float MinVulnerabilityDuration = 0.15f;
    public float MaxVulnerabilityDuration = 1f;
    public float VulnerabilityReferenceSpeed = 15f;
    public float RelaxSpeedTolerance = 1.05f;

    [Header("Attack")]
    public float AttackDamage = 0f;
    public float KnockbackForce = 5f;
    public float AttackSpeed = 1f;

    [Header("Recovery")]
    public float HealPercentOnMobClear = 0.10f;
    public float HealPercentOnBossClear = 0.20f;

    public CharacterStats Clone() => (CharacterStats)MemberwiseClone();
}
