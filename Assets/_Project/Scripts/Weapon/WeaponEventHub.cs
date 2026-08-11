using System.Collections.Generic;
using System;
using UnityEngine;

public class WeaponEventHub : MonoBehaviour
{
    readonly List<IDamageModifier> damageModifiers = new();
    readonly List<IOnHitTrigger> onHitTriggers = new();

    public event Action<HitInfo> OnOwnerHitDealt;

    public void RegisterDamageModifier(IDamageModifier modifier) => damageModifiers.Add(modifier);
    public void UnregisterDamageModifier(IDamageModifier modifier) => damageModifiers.Remove(modifier);

    public void RegisterOnHitTrigger(IOnHitTrigger trigger) => onHitTriggers.Add(trigger);
    public void UnregisterOnHitTrigger(IOnHitTrigger trigger) => onHitTriggers.Remove(trigger);

    public float GetDamageMultiplier(BallHealth target, HitSourceType sourceType)
    {
        float multiplier = 1f;
        foreach (var modifier in damageModifiers)
            multiplier *= modifier.GetDamageMultiplier(target, sourceType);
        return multiplier;
    }

    public bool AnyExtraHitTriggered(BallHealth target, HitSourceType sourceType)
    {
        bool triggered = false;
        foreach (var trigger in onHitTriggers)
            if (trigger.TryTriggerExtraHit(target, sourceType))
                triggered = true;
        return triggered;
    }

    public void ReportHitDealt(HitInfo hit)
    {
        OnOwnerHitDealt?.Invoke(hit);
    }
}
