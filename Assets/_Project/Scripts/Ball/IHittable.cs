using UnityEngine;

public interface IHittable
{
    void ReceiveHit(HitInfo hit);
}

public enum HitSourceType { Weapon, WallImpact, BallCollision }

public readonly struct HitInfo
{
    public readonly GameObject Attacker;
    public readonly GameObject Target;
    public readonly float Damage;
    public readonly Vector2 KnockbackImpulse;
    public readonly HitSourceType SourceType;

    public HitInfo(GameObject attacker, GameObject target, float damage, Vector2 knockbackImpulse, HitSourceType sourceType)
    {
        Attacker = attacker;
        Target = target;
        Damage = damage;
        KnockbackImpulse = knockbackImpulse;
        SourceType = sourceType;
    }
}
