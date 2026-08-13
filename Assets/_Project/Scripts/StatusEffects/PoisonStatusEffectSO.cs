using UnityEngine;

[CreateAssetMenu(menuName = "Status Effects/Poison")]
public class PoisonStatusEffectSO : StatusEffectSO
{
    [Header("Poison")]
    public float DamagePercentPerStackPerSecond = 0.01f;
    public float SlowPercentPerStack = 0.04f;

    public override void OnTick(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        float damagePercent = DamagePercentPerStackPerSecond * instance.Stacks;
        float damage = instance.Source.Health.Stats.EffectiveAttackDamage * damagePercent * TickDeltaTime;
        var hit = new HitInfo(instance.Source, manager.Ball, damage, Vector2.zero, HitSourceType.DOT, DamageElement.Physical);
        manager.Ball.Health.ApplyDamage(hit);
    }

    public override void OnApplied(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlow(manager, instance);

    public override void OnStackAdded(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlow(manager, instance);

    public override void OnRemoved(StatusEffectManager manager, ActiveStatusEffect instance) =>
        manager.SetStatModifier(ModifiableStat.CruiseSpeed, this, 0f);

    void ApplySlow(StatusEffectManager manager, ActiveStatusEffect instance) =>
        manager.SetStatModifier(ModifiableStat.CruiseSpeed, this, -SlowPercentPerStack * instance.Stacks);
}
