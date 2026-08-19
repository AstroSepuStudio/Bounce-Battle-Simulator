using System;
using TMPro;
using UnityEngine;

public class BallHealth : MonoBehaviour
{
    [SerializeField] BallRig ball;
    [SerializeField] CharacterStats baseStats = new();
    [SerializeField] TextMeshPro healthTxt;
    [SerializeField] ColdnessStatusEffectSO coldnessSE;

    float currentHP;

    public CharacterStats Stats { get; private set; }
    public bool IsDead => currentHP <= 0;
    public float CurrentHP => currentHP;

    public event Action<HitInfo> OnDamageTaken;
    public event Action<HitInfo> OnDeath;
    public event Action<HitInfo> OnBlocked;
    public event Action<float> OnHeal;
    public event Action<CharacterStats> OnStatsInitialized;

    public bool IsBoss = false;

    void Awake()
    {
        Stats = baseStats.Clone();
        currentHP = Stats.EffectiveMaxHP;
        UpdateHealthText();
        OnDamageTaken += hit => DamagePopupHandler.Instance.ShowDamage(transform.position, hit.Damage, hit.Element, hit.IsCrit);
        OnBlocked += hit => DamagePopupHandler.Instance.ShowCustomMessage(transform.position, "Blocked");
        OnHeal += amount => DamagePopupHandler.Instance.ShowHeal(transform.position, amount);
    }

    public void ResetHealth()
    {
        currentHP = Stats.EffectiveMaxHP;
        UpdateHealthText();
        ball.StatusEffects.ClearAllEffects();
    }

    public void InitializeFromWeaponData(CharacterStats runtimeStats)
    {
        Stats = runtimeStats;
        currentHP = Stats.EffectiveMaxHP;
        UpdateHealthText();
        OnStatsInitialized?.Invoke(Stats);
    }

    public void ApplyDamage(HitInfo hit)
    {
        if (IsDead) return;

        if (hit.Element == DamageElement.Physical && Stats.BlockChance > 0f && UnityEngine.Random.value < Stats.BlockChance)
        {
            OnBlocked?.Invoke(hit);
            return;
        }

        float effectiveDmg = hit.Attacker != null
            ? hit.Attacker.Health.Stats.GetEffectiveDamage(hit.SourceType, hit.Damage)
            : hit.Damage;

        float mitigatedDmg = Stats.MitigateDamage(hit.Element, effectiveDmg);

        switch (hit.Element)
        {
            case DamageElement.Physical:
                if (hit.SourceType != HitSourceType.DOT && 
                    hit.SourceType != HitSourceType.WallImpact &&
                    hit.SourceType != HitSourceType.Spell)
                {
                    float lifeSteal = mitigatedDmg * hit.Attacker.Health.Stats.LifeSteal;
                    hit.Attacker.Health.Heal(lifeSteal);
                }

                break;
            case DamageElement.Fire:
                break;
            case DamageElement.Ice:
                ball.StatusEffects.ApplyEffect(coldnessSE, hit.Attacker);
                break;
            case DamageElement.Electric:
                break;
            case DamageElement.Water:
                break;
            case DamageElement.True:
                break;
            default:
                break;
        }

        currentHP = Mathf.Clamp(currentHP - mitigatedDmg, 0, Stats.EffectiveMaxHP);
        UpdateHealthText();

        var mitigatedHit = new HitInfo(hit.Attacker, hit.Target, mitigatedDmg, hit.KnockbackImpulse, hit.SourceType, hit.Element, hit.HitID, hit.IsCrit);
        OnDamageTaken?.Invoke(mitigatedHit);
        hit.Attacker.OnDamageDealt?.Invoke(mitigatedHit);

        if (IsDead)
            OnDeath?.Invoke(mitigatedHit);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        currentHP = Mathf.Clamp(currentHP + amount, 0, Stats.EffectiveMaxHP);
        UpdateHealthText();
        OnHeal?.Invoke(amount);
    }

    void UpdateHealthText()
    {
        string hpDisplay;

        if (currentHP < 1)
            hpDisplay = $"{Mathf.Round(currentHP * 10) / 10}";
        else
            hpDisplay = $"{Mathf.Round(currentHP)}";

        healthTxt.text = hpDisplay;
    }
}
