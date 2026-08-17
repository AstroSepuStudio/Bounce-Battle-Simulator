using System;

public interface IWeapon
{
    void Initialize(WeaponDataSO data, CharacterStats stats, BallRig owner, int level = 1);
    void ApplyLevel(int level);
    void SetStopWeapon(bool stop);
    int CurrentLevel { get; }
    event Action<HitInfo> OnHitDealt;
}
