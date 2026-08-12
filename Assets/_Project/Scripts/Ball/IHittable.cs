using UnityEngine;

public interface IHittable
{
    void ReceiveHit(HitInfo hit);
    BallRig GetBall();
}

public enum HitSourceType { Weapon, WallImpact, BallCollision, Bleed, Poison, Burn }

public readonly struct HitInfo
{
    public readonly BallRig Attacker;
    public readonly BallRig Target;
    public readonly float Damage;
    public readonly Vector2 KnockbackImpulse;
    public readonly HitSourceType SourceType;

    public HitInfo(BallRig attacker, BallRig target, float damage, Vector2 knockbackImpulse, HitSourceType sourceType)
    {
        Attacker = attacker;
        Target = target;
        Damage = damage;
        KnockbackImpulse = knockbackImpulse;
        SourceType = sourceType;
    }
}
