using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Status Effects/Bleeding")]
public class BleedingStatusEffectSO : StatusEffectSO
{
    [Header("Bleeding")]
    public float DamagePercentOfCurrentHPPerSecond = 0.01f;

    [Header("Exsanguination")]
    public float DamagePercentOfMaxHP = 0.20f;

    public override void OnTick(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        float damage = manager.Ball.Health.CurrentHP * DamagePercentOfCurrentHPPerSecond * TickDeltaTime;
        var hit = new HitInfo(instance.Source, manager.Ball, damage, Vector2.zero, HitSourceType.DOT, DamageElement.Physical, EffectName);
        manager.Ball.Health.ApplyDamage(hit);
    }

    public override void OnMaxStacksReached(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        float damage = manager.Stats.EffectiveMaxHP * DamagePercentOfMaxHP;
        var hit = new HitInfo(instance.Source, manager.Ball, damage, Vector2.zero, HitSourceType.DOT, DamageElement.Physical, "Exsanguination");
        manager.Ball.Health.ApplyDamage(hit);

        instance.Stacks = 1;
    }
}
