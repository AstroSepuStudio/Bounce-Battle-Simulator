using UnityEngine;

public interface IHittable
{
    void ReceiveHit(HitInfo hit);
    BallHealth GetHealth();
}

public enum HitSourceType { Weapon, WallImpact, BallCollision, Bleed, Poison, Burn }

public readonly struct HitInfo
{
    public readonly BallHealth Attacker;
    public readonly BallHealth Target;
    public readonly float Damage;
    public readonly Vector2 KnockbackImpulse;
    public readonly HitSourceType SourceType;

    public HitInfo(BallHealth attacker, BallHealth target, float damage, Vector2 knockbackImpulse, HitSourceType sourceType)
    {
        Attacker = attacker;
        Target = target;
        Damage = damage;
        KnockbackImpulse = knockbackImpulse;
        SourceType = sourceType;
    }
}
