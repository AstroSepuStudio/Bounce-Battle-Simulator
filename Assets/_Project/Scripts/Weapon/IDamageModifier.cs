using UnityEngine;

public interface IDamageModifier
{
    float GetDamageMultiplier(BallHealth target, HitSourceType sourceType);
}

public interface IOnHitTrigger
{
    bool TryTriggerExtraHit(BallHealth target, HitSourceType sourceType);
}
