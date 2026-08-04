using UnityEngine;

public class W_Hammer : WeaponBase
{
    [SerializeField] float rotationSpeed = 5f;

    float EffectiveRotationSpeed => rotationSpeed * stats.EffectiveAttackSpeed;

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, EffectiveRotationSpeed * Time.deltaTime));
    }

    protected override void HandleValidHit(Collider2D other, IHittable hittable)
    {
        Vector2 dir = (other.transform.position - transform.position).normalized;
        ExecuteHit(other.gameObject, hittable, dir, HitSourceType.Weapon);
    }
}
