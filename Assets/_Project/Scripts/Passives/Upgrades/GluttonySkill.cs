using UnityEngine;

public class GluttonySkill : PassiveSkill
{
    [Header("HP Growth")]
    [SerializeField] float hpGainPerKillBase = 0.06f;
    [SerializeField] float hpGainPerKillAtMax = 0.10f;

    [Header("Max Level Bonus")]
    [SerializeField] float damageReductionPerStack = 0.01f;
    [SerializeField] int maxDamageReductionStacks = 50;

    float hpGainPercent;
    bool isMaxLevel;
    int killStacks;
    float appliedDamageReduction;
    float totalAppliedMaxHPBonus;

    protected override void OnEquip(int level)
    {
        Context.OnDamageDealt -= OnDamageDealt;
        Context.OnDamageDealt += OnDamageDealt;

        ApplyForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        ApplyForLevel(newLevel);
    }

    void ApplyForLevel(int level)
    {
        int maxLevel = Data != null ? Data.MaxLevel : level;
        isMaxLevel = level >= maxLevel;
        hpGainPercent = isMaxLevel ? hpGainPerKillAtMax : hpGainPerKillBase;

        RecalculateDamageReduction();
    }

    void OnDamageDealt(HitInfo hit)
    {
        if (hit.Target == null || !hit.Target.Health.IsDead) return;

        killStacks++;

        float previousMaxHP = Context.Health.Stats.EffectiveMaxHP;
        Context.Health.Stats.MaxHPMultiplier += hpGainPercent;

        float newMaxHP = Context.Health.Stats.EffectiveMaxHP;
        totalAppliedMaxHPBonus += hpGainPercent;

        Context.Health.Heal(newMaxHP - previousMaxHP);

        RecalculateDamageReduction();
    }

    void RecalculateDamageReduction()
    {
        float targetReduction = isMaxLevel ? Mathf.Min(killStacks, maxDamageReductionStacks) * damageReductionPerStack : 0f;

        Context.Health.Stats.DamageTakenMultiplier -= targetReduction - appliedDamageReduction;
        appliedDamageReduction = targetReduction;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        int maxLevel = Data != null ? Data.MaxLevel : toLevel;
        float gain = toLevel >= maxLevel ? hpGainPerKillAtMax : hpGainPerKillBase;

        string text = $"Killing enemies increases Max HP by {gain * 100f:0}%.";

        if (toLevel >= maxLevel)
            text += $"\n\n<b>- Max Level -</b>\n" +
                $"Reduce all incoming damage by {damageReductionPerStack * 100f:0}% for every stack gained " +
                $"(up to {maxDamageReductionStacks * damageReductionPerStack * 100f:0}% reduction).";

        return text;
    }

    public override void OnRemove()
    {
        Context.OnDamageDealt -= OnDamageDealt;

        Context.Health.Stats.MaxHPMultiplier -= totalAppliedMaxHPBonus;
        Context.Health.Stats.DamageTakenMultiplier += appliedDamageReduction;
        appliedDamageReduction = 0f;
    }
}
