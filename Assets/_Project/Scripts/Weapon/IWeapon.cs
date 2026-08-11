using System;
using UnityEngine;

public interface IWeapon
{
    void Initialize(WeaponDataSO data, CharacterStats stats, BallHealth owner, int level = 1);
    void ApplyLevel(int level);
    int CurrentLevel { get; }
    event Action<HitInfo> OnHitDealt;
}
