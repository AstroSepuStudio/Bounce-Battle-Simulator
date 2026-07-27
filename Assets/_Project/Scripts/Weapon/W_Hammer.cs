using System;
using UnityEngine;

public class W_Hammer : MonoBehaviour, IWeapon
{
    [SerializeField] float rotationSpeed = 5f;
    [SerializeField] TriggerEventCaster triggerCaster;
    CharacterStats stats;
    GameObject owner;

    public event Action<HitInfo> OnHitDealt;

    float EffectiveRotationSpeed => rotationSpeed * stats.AttackSpeed;

    void Awake()
    {
        if (triggerCaster == null)
            triggerCaster = GetComponent<TriggerEventCaster>();

        triggerCaster.OnTriggerEnter += HandleTriggerEnter;
    }

    void OnDestroy()
    {
        triggerCaster.OnTriggerEnter -= HandleTriggerEnter;
    }

    public void Initialize(CharacterStats weaponStats, GameObject weaponOwner)
    {
        stats = weaponStats;
        owner = weaponOwner;
        triggerCaster.SetIgnoreRoot(owner);
    }

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, EffectiveRotationSpeed * Time.deltaTime));
    }

    void HandleTriggerEnter(Collider2D other)
    {
        if (!other.TryGetComponent(out IHittable hittable))
            return;

        Vector2 dir = (other.transform.position - transform.position).normalized;
        float knockback = stats.KnockbackForce * stats.AttackSpeed;
        var hit = new HitInfo(owner, other.gameObject, stats.AttackDamage, dir * knockback, HitSourceType.Weapon);

        hittable.ReceiveHit(hit);
        OnHitDealt?.Invoke(hit);
    }
}
