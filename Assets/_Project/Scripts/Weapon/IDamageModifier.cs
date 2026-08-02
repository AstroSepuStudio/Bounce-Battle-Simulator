using UnityEngine;

public interface IDamageModifier
{
    float GetDamageMultiplier(GameObject target, HitSourceType sourceType);
}
