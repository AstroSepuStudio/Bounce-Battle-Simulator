using UnityEngine;

public class HemorrhageSkill : PassiveSkill, IExsanguinationModifier
{
    [SerializeField] BleedingStatusEffectSO bleedingSE;

    [Header("Attack Threshold")]
    [SerializeField] int attacksPerStackBase = 6;
    [SerializeField] int attacksPerStackAtMaxLevel = 1;

    [Header("Max Level Bonus")]
    [SerializeField] int exsanguinationResetStacksAtMax = 5;

    int attacksPerStack;
    int attackCounter;
    bool isMaxLevel;

    public override bool ShowHudProgress => true;
    public override float HudProgressNormalized => attacksPerStack > 0 ? 1 - (float)attackCounter / attacksPerStack : 0f;
    public override string HudValueText => $"{attackCounter}/{attacksPerStack}";

    protected override void OnEquip(int level)
    {
        ApplyForLevel(level);
        Context.StatusEffects.AddExsanguinationModifier(this);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        ApplyForLevel(newLevel);
    }

    void ApplyForLevel(int level)
    {
        int maxLevel = Data != null ? Data.MaxLevel : level;
        isMaxLevel = level >= maxLevel;

        float t = (float)(level - 1) / (maxLevel - 1);
        attacksPerStack = (int)Mathf.Lerp(attacksPerStackBase, attacksPerStackAtMaxLevel, t);

        attackCounter = 0;

        Context.OnDamageDealt -= OnDamageDealt;
        Context.OnDamageDealt += OnDamageDealt;
    }

    void OnDamageDealt(HitInfo hit)
    {
        if (hit.Target == null || 
            hit.SourceType == HitSourceType.DOT || hit.SourceType == HitSourceType.Spell || 
            hit.SourceType == HitSourceType.WallImpact || hit.SourceType == HitSourceType.BallCollision) return;

        attackCounter++;
        if (attackCounter < attacksPerStack) return;

        attackCounter = 0;
        hit.Target.StatusEffects.ApplyEffect(bleedingSE, Context);
    }

    public int GetExsanguinationResetStacks() => isMaxLevel ? exsanguinationResetStacksAtMax : 1;

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        int maxLevel = Data != null ? Data.MaxLevel : toLevel;
        float t = (float)(fromLevel - 1) / (maxLevel - 1);
        float from = (int)Mathf.Lerp(attacksPerStackBase, attacksPerStackAtMaxLevel, t);

        t = (float)(toLevel - 1) / (maxLevel - 1); ;
        float to = (int)Mathf.Lerp(attacksPerStackBase, attacksPerStackAtMaxLevel, t);

        string text = $"Every {DescriptionFormat.ValueRange(fromLevel <= 0 ? 0 : from, to)} attacks, apply a stack of Bleeding to the target.";

        if (toLevel >= maxLevel)
            text += $"\n\n<b>- Max Level -</b>" +
                    $"\nProducing Exsanguination now resets Bleeding stacks to {exsanguinationResetStacksAtMax} instead of 1.";

        return text;
    }

    public override void OnRemove()
    {
        Context.OnDamageDealt -= OnDamageDealt;
        Context.StatusEffects.RemoveExsanguinationModifier(this);
    }
}
