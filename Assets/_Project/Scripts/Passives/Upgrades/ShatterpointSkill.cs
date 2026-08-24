using UnityEngine;

public class ShatterpointSkill : PassiveSkill, IDamageModifier, IExecuteChecker
{
    [SerializeField] StatusEffectSO slownessSE;
    [SerializeField] StatusEffectSO frozenSE;

    [Header("Bonus Damage per Slow Stack")]
    [SerializeField] float dmgPerStackBase = 0.05f;
    [SerializeField] float dmgPerStackAtMax = 0.10f;

    [Header("Max Level Bonus")]
    [SerializeField] float executeHpThreshold = 0.30f;

    float dmgPerStack;
    bool isMaxLevel;

    protected override void OnEquip(int level)
    {
        Context.WeaponEvents.RegisterDamageModifier(this);
        Context.WeaponEvents.RegisterExecuteChecker(this);

        ApplyForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        ApplyForLevel(newLevel);
    }

    void ApplyForLevel(int level)
    {
        isMaxLevel = level >= Data.MaxLevel;

        float t = (float)(level - 1) / Mathf.Max(1, Data.MaxLevel - 1);
        dmgPerStack = Mathf.Lerp(dmgPerStackBase, dmgPerStackAtMax, t);
    }

    public float GetDamageMultiplier(BallRig target, HitSourceType sourceType)
    {
        if (sourceType != HitSourceType.Melee)
            return 1f;
        if (target == null)
            return 1f;

        int stacks = target.StatusEffects.GetStackCount(slownessSE);
        if (stacks <= 0)
            return 1f;

        return 1f + dmgPerStack * stacks;
    }

    public bool TryExecute(BallRig target, HitSourceType sourceType)
    {
        if (sourceType != HitSourceType.Melee)
            return false;
        if (!isMaxLevel)
            return false;
        if (target == null || target.Health.IsBoss)
            return false;
        if (!target.StatusEffects.HasEffect(frozenSE))
            return false;

        float hpPercent = target.Health.CurrentHP / target.Health.Stats.EffectiveMaxHP;
        return hpPercent < executeHpThreshold;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        int maxLevel = Data != null ? Data.MaxLevel : toLevel;

        float dmgFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(dmgPerStackBase, dmgPerStackAtMax, (float)(fromLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;
        float dmgTo = Mathf.Lerp(dmgPerStackBase, dmgPerStackAtMax, (float)(toLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;

        string text = $"Deal {DescriptionFormat.PercentRange(dmgFrom, dmgTo)} bonus damage to slowed enemies per stack.";

        if (toLevel >= maxLevel)
            text += $"\n\n<b>- Max Level -</b>\n" +
                $"Melee hits instantly kill any non-boss enemy under {executeHpThreshold * 100f:0}% HP if they are Frozen.";

        return text;
    }

    public override void OnRemove()
    {
        Context.WeaponEvents.UnregisterDamageModifier(this);
        Context.WeaponEvents.UnregisterExecuteChecker(this);
    }
}
