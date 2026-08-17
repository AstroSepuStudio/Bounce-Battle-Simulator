using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Status Effects/Poison")]
public class PoisonStatusEffectSO : StatusEffectSO
{
    [Header("Poison")]
    public float DamagePercentPerStackPerSecond = 0.01f;

    [Header("Slow")]
    public SlownessStatusEffectSO SlownessEffect;

    public override void OnTick(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        float damagePercent = DamagePercentPerStackPerSecond * instance.Stacks;
        float damage = instance.Source.Health.Stats.EffectiveAttackDamage * damagePercent * TickDeltaTime;
        var hit = new HitInfo(instance.Source, manager.Ball, damage, Vector2.zero, HitSourceType.DOT, DamageElement.Physical, "Poison");
        manager.Ball.Health.ApplyDamage(hit);
    }

    public override void OnApplied(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlowStack(manager, instance);

    public override void OnStackAdded(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlowStack(manager, instance);

    void ApplySlowStack(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        if (SlownessEffect != null)
            manager.ApplyEffect(SlownessEffect, instance.Source);
    }
}
