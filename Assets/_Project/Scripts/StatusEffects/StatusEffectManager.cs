using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BallHealth))]
public class StatusEffectManager : MonoBehaviour
{
    [SerializeField] BallRig ball;

    readonly Dictionary<StatusEffectSO, ActiveStatusEffect> activeEffects = new();
    readonly List<StatusEffectSO> keysBuffer = new();
    readonly List<StatusEffectSO> expiredBuffer = new();
    readonly Dictionary<ModifiableStat, IStatModifier> statModifiers = new();
    public readonly List<IExsanguinationModifier> exsanguinationModifiers = new();

    public GameObject Owner => gameObject;
    public BallRig Ball => ball;
    public CharacterStats Stats => ball.Health.Stats;

    public event Action<StatusEffectSO> OnStatusEffectModified;
    public event Action<ActiveStatusEffect> OnEffectApplied;
    public event Action<ActiveStatusEffect> OnStackAdded;
    public event Action<ActiveStatusEffect> OnMaxStacksReached;
    public event Action<ActiveStatusEffect> OnStackRemoved;
    public event Action<StatusEffectSO> OnEffectRemoved;

    float baseFireResistance, baseIceResistance, baseElectricResistance, baseWaterResistance;

    void Awake()
    {
        if (ball == null)
            ball = GetComponent<BallRig>();
    }

    private void Start()
    {
        BuildStatModifiers();
    }

    void BuildStatModifiers()
    {
        if (ball == null)
            ball = GetComponent<BallRig>();

        baseFireResistance = Stats.FireResistance;
        baseIceResistance = Stats.IceResistance;
        baseElectricResistance = Stats.ElectricResistance;
        baseWaterResistance = Stats.WaterResistance;

        statModifiers[ModifiableStat.AttackDamage] = new PercentModifierStat(Stats.AttackDamageMultiplier);
        statModifiers[ModifiableStat.AttackSpeed] = new PercentModifierStat(Stats.AttackSpeedMultiplier);
        statModifiers[ModifiableStat.CruiseSpeed] = new PercentModifierStat(Stats.CruiseSpeedMultiplier);
        statModifiers[ModifiableStat.KnockbackForce] = new PercentModifierStat(Stats.KnockbackForceMultiplier);
        statModifiers[ModifiableStat.MaxHP] = new PercentModifierStat(Stats.MaxHPMultiplier);

        statModifiers[ModifiableStat.FireResistance] = new AdditiveModifierStat();
        statModifiers[ModifiableStat.IceResistance] = new AdditiveModifierStat();
        statModifiers[ModifiableStat.ElectricResistance] = new AdditiveModifierStat();
        statModifiers[ModifiableStat.WaterResistance] = new AdditiveModifierStat();
    }

    public void AddExsanguinationModifier(IExsanguinationModifier modifier)
    {
        if (exsanguinationModifiers.Contains(modifier)) return;
        exsanguinationModifiers.Add(modifier);
    }

    public void RemoveExsanguinationModifier(IExsanguinationModifier modifier)
    {
        if (exsanguinationModifiers.Contains(modifier))
            exsanguinationModifiers.Remove(modifier);
    }

    void Update()
    {
        if (activeEffects.Count == 0) return;

        float dt = Time.deltaTime;
        keysBuffer.Clear();
        keysBuffer.AddRange(activeEffects.Keys);
        expiredBuffer.Clear();

        foreach (var data in keysBuffer)
        {
            if (ball.Health.IsDead) break;
            if (!activeEffects.TryGetValue(data, out var instance)) continue;

            if (data.TicksPerSecond > 0)
            {
                instance.TickTimer -= dt;
                if (instance.TickTimer <= 0f)
                {
                    instance.TickTimer += data.TickDeltaTime;
                    data.OnTick(this, instance);
                }
            }

            if (data.Duration > 0f)
            {
                instance.RemainingDuration -= dt;
                if (instance.RemainingDuration <= 0f)
                    expiredBuffer.Add(data);
            }
        }

        foreach (var data in expiredBuffer)
            ExpireEffect(data);
    }

    public ActiveStatusEffect ApplyEffect(StatusEffectSO data, BallRig source, int stacksToAdd = 1)
    {
        if (data == null || stacksToAdd <= 0) return null;

        if (activeEffects.TryGetValue(data, out var existing))
        {
            if (data.RefreshDurationOnApply)
                existing.RemainingDuration = data.Duration;

            existing.Source = source;

            if (data.Stackable && existing.Stacks < data.MaxStacks)
            {
                int previousStacks = existing.Stacks;
                existing.Stacks = Mathf.Min(existing.Stacks + stacksToAdd, data.MaxStacks);

                data.OnStackAdded(this, existing);
                OnStackAdded?.Invoke(existing);
                OnStatusEffectModified?.Invoke(data);

                if (previousStacks < data.MaxStacks && existing.Stacks >= data.MaxStacks)
                {
                    data.OnMaxStacksReached(this, existing);
                    OnMaxStacksReached?.Invoke(existing);
                }
            }

            return existing;
        }

        var instance = new ActiveStatusEffect(data, source) { Stacks = 1 };
        activeEffects[data] = instance;

        data.OnApplied(this, instance);
        OnEffectApplied?.Invoke(instance);
        OnStatusEffectModified?.Invoke(data);

        if (data.Stackable && data.MaxStacks <= 1)
        {
            data.OnMaxStacksReached(this, instance);
            OnMaxStacksReached?.Invoke(instance);
        }

        return instance;
    }

    public void RemoveStack(StatusEffectSO data, int stacksToRemove = 1)
    {
        if (!activeEffects.TryGetValue(data, out var instance)) return;

        instance.Stacks -= stacksToRemove;
        data.OnStackRemoved(this, instance);
        OnStackRemoved?.Invoke(instance);
        OnStatusEffectModified?.Invoke(data);

        if (instance.Stacks <= 0)
            RemoveEffect(data);
    }

    public void ClearAllEffects()
    {
        if (activeEffects.Count == 0) return;

        List<StatusEffectSO> toRemove = new(activeEffects.Keys);

        foreach (var data in toRemove)
            RemoveEffect(data);
    }

    public void RemoveEffect(StatusEffectSO data)
    {
        if (!activeEffects.TryGetValue(data, out var instance)) return;

        activeEffects.Remove(data);
        data.OnRemoved(this, instance);
        OnEffectRemoved?.Invoke(data);
        OnStatusEffectModified?.Invoke(data);
    }

    void ExpireEffect(StatusEffectSO data)
    {
        if (!activeEffects.TryGetValue(data, out var instance)) return;

        activeEffects.Remove(data);
        data.OnExpired(this, instance);
        data.OnRemoved(this, instance);
        OnEffectRemoved?.Invoke(data);
        OnStatusEffectModified?.Invoke(data);
    }

    public void SetStatModifier(ModifiableStat stat, object source, float percent)
    {
        if (!statModifiers.TryGetValue(stat, out var modifier)) return;

        modifier.SetContribution(source, percent);
        ApplyStatModifier(stat, modifier);
    }

    void ApplyStatModifier(ModifiableStat stat, IStatModifier modifier)
    {
        switch (stat)
        {
            case ModifiableStat.AttackDamage: Stats.AttackDamageMultiplier = modifier.Total; break;
            case ModifiableStat.AttackSpeed: Stats.AttackSpeedMultiplier = modifier.Total; break;
            case ModifiableStat.CruiseSpeed: Stats.CruiseSpeedMultiplier = modifier.Total; break;
            case ModifiableStat.KnockbackForce: Stats.KnockbackForceMultiplier = modifier.Total; break;
            case ModifiableStat.MaxHP: Stats.MaxHPMultiplier = modifier.Total; break;
            case ModifiableStat.FireResistance: Stats.FireResistance = baseFireResistance + modifier.Total; break;
            case ModifiableStat.IceResistance: Stats.IceResistance = baseIceResistance + modifier.Total; break;
            case ModifiableStat.ElectricResistance: Stats.ElectricResistance = baseElectricResistance + modifier.Total; break;
            case ModifiableStat.WaterResistance: Stats.WaterResistance = baseWaterResistance + modifier.Total; break;
        }
    }

    public void HandleCollision(Collision2D collision)
    {
        if (activeEffects.Count == 0) return;

        keysBuffer.Clear();
        keysBuffer.AddRange(activeEffects.Keys);

        foreach (var data in keysBuffer)
        {
            if (data is ICollisionReactiveEffect reactive && activeEffects.TryGetValue(data, out var instance))
                reactive.OnOwnerCollision(this, instance, collision);
        }
    }

    public void NotifyStackAddition(ActiveStatusEffect statusEffect) => OnStackAdded?.Invoke(statusEffect);

    public void NotifyStackRemoval(ActiveStatusEffect statusEffect) => OnStackRemoved?.Invoke(statusEffect);

    public bool HasEffect(StatusEffectSO data) => activeEffects.ContainsKey(data);

    public int GetStackCount(StatusEffectSO data) => activeEffects.TryGetValue(data, out var instance) ? instance.Stacks : 0;

    public float GetRemainingDuration(StatusEffectSO data) => activeEffects.TryGetValue(data, out var instance) ? instance.RemainingDuration : 0f;

    public bool TryGetEffect(StatusEffectSO data, out ActiveStatusEffect instance) => activeEffects.TryGetValue(data, out instance);

    public IReadOnlyCollection<ActiveStatusEffect> GetActiveEffects() => activeEffects.Values;
}
