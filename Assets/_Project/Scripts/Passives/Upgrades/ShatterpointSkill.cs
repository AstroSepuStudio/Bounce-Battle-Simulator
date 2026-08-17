using UnityEngine;

public class ShatterpointSkill : PassiveSkill, IDamageModifier, IExecuteChecker
{
    [SerializeField] StatusEffectSO slownessSE;
    [SerializeField] StatusEffectSO frozenSE;
    [SerializeField] float slowedDamagePercentPerLevel = 0.05f;
    [SerializeField] int executeUnlockLevel = 10;
    [SerializeField] float executeHpThreshold = 0.30f;

    WeaponEventHub eventHub;

    protected override void OnEquip(int level)
    {
        eventHub = Context.WeaponEvents;
        eventHub.RegisterDamageModifier(this);
        eventHub.RegisterExecuteChecker(this);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel) { }

    public float GetDamageMultiplier(BallRig target, HitSourceType sourceType)
    {
        if (sourceType != HitSourceType.Melee)
            return 1f;

        if (target == null || !target.StatusEffects.HasEffect(slownessSE))
            return 1f;

        float multiplier = 1f + slowedDamagePercentPerLevel * CurrentLevel;

        return multiplier;
    }

    public bool TryExecute(BallRig target, HitSourceType sourceType)
    {
        if (sourceType != HitSourceType.Melee)
            return false;

        if (CurrentLevel < executeUnlockLevel)
            return false;

        if (target == null || target.Health.IsBoss)
            return false;

        if (!target.StatusEffects.HasEffect(frozenSE))
            return false;

        float hpPercent = target.Health.CurrentHP / target.Health.Stats.EffectiveMaxHP;
        bool underThreshold = hpPercent < executeHpThreshold;

        return underThreshold;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float dmgFrom = slowedDamagePercentPerLevel * fromLevel * 100f;
        float dmgTo = slowedDamagePercentPerLevel * toLevel * 100f;

        string text = $"Deal {DescriptionFormat.PercentRange(dmgFrom, dmgTo)} bonus damage to slowed enemies.";

        if (toLevel >= executeUnlockLevel)
            text += $"\n\n<b>- Max Level -</b>\nMelee hits instantly kill non-boss enemies under {executeHpThreshold * 100f:0}% HP if they are Frozen.";

        return text;
    }

    public override void OnRemove()
    {
        eventHub.UnregisterDamageModifier(this);
        eventHub.UnregisterExecuteChecker(this);
    }
}
