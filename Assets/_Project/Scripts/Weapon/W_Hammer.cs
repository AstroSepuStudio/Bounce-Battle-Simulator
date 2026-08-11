using UnityEngine;

public class W_Hammer : WeaponBase
{
    [SerializeField] float rotationSpeed = 5f;

    float EffectiveRotationSpeed => rotationSpeed * stats.EffectiveAttackSpeed;

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, EffectiveRotationSpeed * Time.deltaTime));
    }

    protected override void HandleValidHit(IHittable hittable)
    {
        Vector2 dir = (hittable.GetHealth().transform.position - transform.position).normalized;
        ExecuteHit(hittable.GetHealth(), hittable, dir, HitSourceType.Weapon);
    }
}
