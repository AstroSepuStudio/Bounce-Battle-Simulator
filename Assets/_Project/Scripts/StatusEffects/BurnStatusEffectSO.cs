using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Status Effects/Burn")]
public class BurnStatusEffectSO : StatusEffectSO, ICollisionReactiveEffect
{
    [Header("Burn")]
    public float DamagePercentOfAttackPerSecond = 0.10f;
    [Range(0f, 1f)] public float IgniteChanceOnCollision = 0.5f;

    public override void OnTick(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        if (instance.Source == null)
            return;

        float damage = instance.Source.Health.Stats.EffectiveAttackDamage * DamagePercentOfAttackPerSecond * TickDeltaTime;
        var hit = new HitInfo(instance.Source, manager.Ball, damage, Vector2.zero, HitSourceType.DOT, DamageElement.Fire, "Burn");
        manager.Ball.Health.ApplyDamage(hit);
    }

    public void OnOwnerCollision(StatusEffectManager manager, ActiveStatusEffect instance, Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(manager.Owner.tag))
            return;

        if (!collision.gameObject.TryGetComponent(out StatusEffectManager otherManager))
            return;

        if (Random.value > IgniteChanceOnCollision)
            return;

        otherManager.ApplyEffect(this, instance.Source);
    }
}
