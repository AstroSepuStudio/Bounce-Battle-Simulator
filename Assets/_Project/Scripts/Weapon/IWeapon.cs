using System;
using UnityEngine;

public interface IWeapon
{
    void Initialize(CharacterStats stats, GameObject weaponOwner);
    event Action<HitInfo> OnHitDealt;
}
