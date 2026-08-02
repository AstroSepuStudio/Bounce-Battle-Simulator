using System.Collections.Generic;
using System;
using UnityEngine;

public class WeaponEventHub : MonoBehaviour
{
    readonly List<IDamageModifier> damageModifiers = new();

    public event Action<HitInfo> OnOwnerHitDealt;

    public void RegisterDamageModifier(IDamageModifier modifier) => damageModifiers.Add(modifier);
    public void UnregisterDamageModifier(IDamageModifier modifier) => damageModifiers.Remove(modifier);

    public float GetDamageMultiplier(GameObject target, HitSourceType sourceType)
    {
        float multiplier = 1f;
        foreach (var modifier in damageModifiers)
            multiplier *= modifier.GetDamageMultiplier(target, sourceType);
        return multiplier;
    }

    public void ReportHitDealt(HitInfo hit)
    {
        OnOwnerHitDealt?.Invoke(hit);
    }
}
