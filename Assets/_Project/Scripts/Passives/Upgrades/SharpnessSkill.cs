using System.Collections.Generic;
using UnityEngine;

public class SharpnessSkill : PassiveSkill, IDamageModifier
{
    [SerializeField] float meleeDamagePercentPerLevel = 0.05f;
    [SerializeField] int newTargetBonusUnlockLevel = 10;
    [SerializeField] float newTargetBonusMultiplier = 1.5f;

    float appliedBonus;
    WeaponEventHub eventHub;
    RoundSystem roundSystem;
    readonly HashSet<BallRig> hitTargetsThisRound = new();

    protected override void OnEquip(int level)
    {
        eventHub = Context.Owner.GetComponent<WeaponEventHub>();
        if (eventHub != null)
        {
            eventHub.RegisterDamageModifier(this);
            eventHub.OnOwnerHitDealt += HandleOwnerHitDealt;
        }

        roundSystem = Context.RoundSystem;
        if (roundSystem != null)
            roundSystem.OnRoundStarted += HandleRoundStarted;

        ApplyBonusForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        RemoveAppliedBonus();
        ApplyBonusForLevel(newLevel);
    }

    void ApplyBonusForLevel(int level)
    {
        appliedBonus = meleeDamagePercentPerLevel * level;
        Context.Health.Stats.AttackDamageMultiplier += appliedBonus;
    }

    void RemoveAppliedBonus()
    {
        Context.Health.Stats.AttackDamageMultiplier -= appliedBonus;
        appliedBonus = 0f;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float atkFrom = meleeDamagePercentPerLevel * fromLevel * 100f;
        float atkTo = meleeDamagePercentPerLevel * toLevel * 100f;

        string text = $"Increases Attack by {DescriptionFormat.PercentRange(atkFrom, atkTo)}";

        if (toLevel >= newTargetBonusUnlockLevel)
            text += $"\n\n<b>- Precise Strike -</b>\n" +
                $"Melee attacks deal {100 * newTargetBonusMultiplier}% extra damage to every new target.";

        return text;
    }

    public override void OnRemove()
    {
        if (eventHub != null)
        {
            eventHub.UnregisterDamageModifier(this);
            eventHub.OnOwnerHitDealt -= HandleOwnerHitDealt;
        }
        if (roundSystem != null)
            roundSystem.OnRoundStarted -= HandleRoundStarted;

        RemoveAppliedBonus();
    }

    public float GetDamageMultiplier(BallRig target, HitSourceType sourceType)
    {
        if (sourceType != HitSourceType.Melee)
            return 1f;

        if (CurrentLevel >= newTargetBonusUnlockLevel && !hitTargetsThisRound.Contains(target))
            return newTargetBonusMultiplier;

        return 1f;
    }

    void HandleOwnerHitDealt(HitInfo hit)
    {
        hitTargetsThisRound.Add(hit.Target);
    }

    void HandleRoundStarted(int round, RoundType type)
    {
        hitTargetsThisRound.Clear();
    }
}
