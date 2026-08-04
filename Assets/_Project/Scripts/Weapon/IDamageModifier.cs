using UnityEngine;

public interface IDamageModifier
{
    float GetDamageMultiplier(GameObject target, HitSourceType sourceType);
}

public interface IOnHitTrigger
{
    bool TryTriggerExtraHit(GameObject target, HitSourceType sourceType);
}
