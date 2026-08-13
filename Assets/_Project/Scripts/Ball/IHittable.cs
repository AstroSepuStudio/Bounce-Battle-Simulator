using System;
using UnityEngine;

public interface IHittable
{
    void ReceiveHit(HitInfo hit);
    BallRig GetBall();
}

public enum HitSourceType { Weapon, Melee, Ranged, WallImpact, BallCollision, DOT, Spell }

public readonly struct HitInfo
{
    public readonly BallRig Attacker;
    public readonly BallRig Target;
    public readonly float Damage;
    public readonly Vector2 KnockbackImpulse;
    public readonly HitSourceType SourceType;
    public readonly DamageElement Element;

    public HitInfo(BallRig attacker, BallRig target, float damage, Vector2 knockbackImpulse, 
        HitSourceType sourceType, DamageElement element)
    {
        Attacker = attacker;
        Target = target;
        Damage = damage;
        KnockbackImpulse = knockbackImpulse;
        SourceType = sourceType;
        Element = element;
    }
}

[Flags]
public enum ItemTag
{
    None = 0,

    Physical = 1 << 0,
    Fire = 1 << 1,
    Ice = 1 << 2,
    Electric = 1 << 3,
    Water = 1 << 4,

    Melee = 1 << 5,
    Ranged = 1 << 6,
    AoE = 1 << 7,
    SingleTarget = 1 << 8,

    Heavy = 1 << 9,
    Light = 1 << 10,

    Healing = 1 << 11,
    Economy = 1 << 12,
    Setup = 1 << 13,
}

public enum DamageElement
{
    Physical,
    Fire,
    Ice,
    Electric,
    Water
}
