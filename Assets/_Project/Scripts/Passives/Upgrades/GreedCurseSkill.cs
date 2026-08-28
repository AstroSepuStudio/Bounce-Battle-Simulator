using UnityEngine;

public class GreedCurseSkill : PassiveSkill, IDamageModifier
{
    [Header("Gold Gain")]
    [SerializeField] float goldGainBonusBase = 0.30f;
    [SerializeField] float goldGainBonusAtMax = 1.00f;

    [Header("Damage Taken")]
    [SerializeField] float damageTakenBonusBase = 0.10f;
    [SerializeField] float damageTakenBonusAtMax = 0.30f;

    [Header("Max Level Bonus")]
    [SerializeField] float damagePerGoldHeld = 0.01f;
    [SerializeField] int goldPerStack = 100;

    float appliedGoldGain;
    float appliedDamageTaken;
    bool isMaxLevel;

    protected override void OnEquip(int level)
    {
        Context.WeaponEvents.RegisterDamageModifier(this);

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
        float newGoldGain = Mathf.Lerp(goldGainBonusBase, goldGainBonusAtMax, t);
        float newDamageTaken = Mathf.Lerp(damageTakenBonusBase, damageTakenBonusAtMax, t);

        Context.Health.Stats.GoldGainMultiplier += newGoldGain - appliedGoldGain;
        appliedGoldGain = newGoldGain;

        Context.Health.Stats.DamageTakenMultiplier += newDamageTaken - appliedDamageTaken;
        appliedDamageTaken = newDamageTaken;
    }

    public float GetDamageMultiplier(BallRig target, HitSourceType sourceType)
    {
        if (!isMaxLevel) return 1f;

        int stacks = SaveDataManager.Instance.Currency.Gold / goldPerStack;
        return 1f + stacks * damagePerGoldHeld;
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        int maxLevel = Data != null ? Data.MaxLevel : toLevel;

        float goldFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(goldGainBonusBase, goldGainBonusAtMax, (float)(fromLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;
        float goldTo = Mathf.Lerp(goldGainBonusBase, goldGainBonusAtMax, (float)(toLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;

        float dmgFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(damageTakenBonusBase, damageTakenBonusAtMax, (float)(fromLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;
        float dmgTo = Mathf.Lerp(damageTakenBonusBase, damageTakenBonusAtMax, (float)(toLevel - 1) / Mathf.Max(1, maxLevel - 1)) * 100f;

        string text = $"Gain {DescriptionFormat.PercentRange(goldFrom, goldTo)} more Gold.\n" +
            $"Take {DescriptionFormat.PercentRange(dmgFrom, dmgTo)} more damage.";

        if (toLevel >= maxLevel)
            text += $"\n\n<b>- Max Level -</b>\n" +
                $"Deal +{damagePerGoldHeld * 100f:0}% extra damage for every {goldPerStack} Gold held.";

        return text;
    }

    public override void OnRemove()
    {
        Context.WeaponEvents.UnregisterDamageModifier(this);

        Context.Health.Stats.GoldGainMultiplier -= appliedGoldGain;
        Context.Health.Stats.DamageTakenMultiplier -= appliedDamageTaken;
    }
}
