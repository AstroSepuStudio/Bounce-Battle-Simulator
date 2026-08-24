using UnityEngine;

public class DeepWoundsSkill : PassiveSkill, IDamageModifier
{
    [Header("Stacking")]
    [SerializeField] float perStackPercentBase = 0.05f;
    [SerializeField] float perStackPercentAtMax = 0.10f;
    [SerializeField] int maxStacks = 10;

    float perStackPercent;
    bool isMaxLevel;
    int stackCount;
    BallRig currentTarget;

    protected override void OnEquip(int level)
    {
        Context.WeaponEvents.RegisterDamageModifier(this);
        Context.WeaponEvents.OnOwnerHitDealt += HandleOwnerHitDealt;
        Context.RoundSystem.OnRoundStarted += HandleRoundStarted;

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

        float t = (float)(level - 1) / Mathf.Max(1, maxLevel - 1);
        perStackPercent = Mathf.Lerp(perStackPercentBase, perStackPercentAtMax, t);
    }

    public float GetDamageMultiplier(BallRig target, HitSourceType sourceType)
    {
        //if (sourceType != HitSourceType.Melee || sourceType != HitSourceType.Ranged) return 1f;
        if (target != currentTarget) return 1f;

        return 1f + stackCount * perStackPercent;
    }

    void HandleOwnerHitDealt(HitInfo hit)
    {
        if (hit.SourceType != HitSourceType.Melee) return;

        if (hit.Target == currentTarget)
        {
            stackCount = Mathf.Min(stackCount + 1, maxStacks);
        }
        else
        {
            stackCount = isMaxLevel ? Mathf.Max(stackCount - 1, 0) : 0;
            currentTarget = hit.Target;
        }
    }

    void HandleRoundStarted(int round, RoundType type)
    {
        stackCount = 0;
        currentTarget = null;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        int maxLevel = Data != null ? Data.MaxLevel : toLevel;

        float pctFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(perStackPercentBase, perStackPercentAtMax, (float)(fromLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;
        float pctTo = Mathf.Lerp(perStackPercentBase, perStackPercentAtMax, (float)(toLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;
        float capTo = pctTo * maxStacks;

        string text = $"Consecutive attacks against the same target increase damage dealt to it by " +
            $"{DescriptionFormat.PercentRange(pctFrom, pctTo)} (up to {capTo:0}%)." +
            $"\nHitting another target resets the stacks.";

        if (toLevel >= maxLevel)
            text += "\n\n<b>- Max Level -</b>\n" +
                "Hitting another target now removes 1 stack instead of resetting them.";

        return text;
    }

    public override void OnRemove()
    {
        Context.WeaponEvents.UnregisterDamageModifier(this);
        Context.WeaponEvents.OnOwnerHitDealt -= HandleOwnerHitDealt;
        Context.RoundSystem.OnRoundStarted -= HandleRoundStarted;
    }
}
