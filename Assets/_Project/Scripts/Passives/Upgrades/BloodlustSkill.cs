using UnityEngine;

public class BloodlustSkill : PassiveSkill
{
    [SerializeField] BleedingStatusEffectSO bleedingSE;

    [Header("Life-steal")]
    [SerializeField] float lifeStealPercentAtLevel1 = 0.03f;
    [SerializeField] float lifeStealPercentAtMaxLevel = 0.18f;

    [Header("Bleeding Bonus (Max Level)")]
    [SerializeField] BleedingStatusEffectSO bleedingSO;
    [SerializeField] float bleedDamageHealPercent = 0.20f;

    float appliedLifeSteal;
    bool bleedBonusActive;

    protected override void OnEquip(int level)
    {
        ApplyForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        ApplyForLevel(newLevel);
    }

    void ApplyForLevel(int level)
    {
        int maxLevel = Data != null ? Data.MaxLevel : level;
        float newLifeSteal = Mathf.Lerp(lifeStealPercentAtLevel1, lifeStealPercentAtMaxLevel,
            (float)(level - 1) / Mathf.Max(1, maxLevel - 1));

        Context.Health.Stats.LifeSteal += newLifeSteal - appliedLifeSteal;
        appliedLifeSteal = newLifeSteal;

        SetBleedBonusActive(level >= maxLevel);
    }

    void SetBleedBonusActive(bool active)
    {
        if (active == bleedBonusActive) return;
        bleedBonusActive = active;

        if (active)
            Context.OnDamageDealt += OnDamageDealt;
        else
            Context.OnDamageDealt -= OnDamageDealt;
    }

    void OnDamageDealt(HitInfo hit)
    {
        if (!hit.HitID.Equals(bleedingSE.EffectName)) return;

        float healAmount = hit.Damage * bleedDamageHealPercent;
        Context.Health.Heal(healAmount);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        int maxLevel = Data != null ? Data.MaxLevel : toLevel;
        float lsFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(lifeStealPercentAtLevel1, lifeStealPercentAtMaxLevel,
            (float)(fromLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;
        float lsTo = Mathf.Lerp(lifeStealPercentAtLevel1, lifeStealPercentAtMaxLevel,
            (float)(toLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;

        string text = $"Gain {DescriptionFormat.PercentRange(lsFrom, lsTo)} Life-steal.";

        if (toLevel >= maxLevel)
            text += $"\n\n<b>- Max Level -</b>\nHeal {bleedDamageHealPercent * 100f:0}% of the damage dealt by Bleeding effects.";

        return text;
    }

    public override void OnRemove()
    {
        Context.Health.Stats.LifeSteal -= appliedLifeSteal;
        appliedLifeSteal = 0f;
        SetBleedBonusActive(false);
    }
}
