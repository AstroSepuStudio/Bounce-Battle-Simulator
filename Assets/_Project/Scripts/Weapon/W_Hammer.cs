using UnityEngine;

public class W_Hammer : WeaponBase
{
    [SerializeField] float rotationSpeed = 5f;

    float EffectiveRotationSpeed => rotationSpeed * stats.EffectiveAttackSpeed;

    void Update()
    {
        if (StopWeapon) return;
        transform.Rotate(new Vector3(0, 0, EffectiveRotationSpeed * Time.deltaTime));
    }

    protected override void HandleValidHit(IHittable hittable)
    {
        if (StopWeapon) return;
        Vector2 dir = (hittable.GetBall().transform.position - transform.position).normalized;
        ExecuteHit(hittable.GetBall(), hittable, dir, HitSourceType.Melee);
    }

    protected override void OnStopWeapon() { }
    protected override void OnResumeWeapon() { }
}
