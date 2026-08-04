using System;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour, IWeapon
{
    [SerializeField] protected TriggerEventCaster triggerCaster;

    protected CharacterStats stats;
    protected GameObject owner;
    protected WeaponEventHub eventHub;
    protected WeaponDataSO data;

    public int CurrentLevel { get; private set; } = 1;
    public event Action<HitInfo> OnHitDealt;

    void Awake()
    {
        if (triggerCaster == null)
            triggerCaster = GetComponent<TriggerEventCaster>();
        triggerCaster.OnTriggerEnter += HandleTriggerEnterInternal;
        OnAwake();
    }

    void OnDestroy()
    {
        triggerCaster.OnTriggerEnter -= HandleTriggerEnterInternal;
        OnWeaponDestroy();
    }

    public void Initialize(WeaponDataSO weaponData, CharacterStats runtimeStats, GameObject weaponOwner, int level = 1)
    {
        data = weaponData;
        stats = runtimeStats;
        owner = weaponOwner;
        eventHub = owner.GetComponent<WeaponEventHub>();
        triggerCaster.SetIgnoreRoot(owner);

        OnInitialize();
        ApplyLevel(level);
    }

    public void ApplyLevel(int level)
    {
        int maxLevel = data != null ? data.maxLevel : 10;
        CurrentLevel = Mathf.Clamp(level, 1, maxLevel);
        int levelsAboveBase = CurrentLevel - 1;

        if (data != null)
        {
            stats.AttackDamageMultiplier = 1f + data.attackDamagePerLevel * levelsAboveBase;
            stats.KnockbackForceMultiplier = 1f + data.knockbackForcePerLevel * levelsAboveBase;
            stats.AttackSpeedMultiplier = 1f + data.attackSpeedPerLevel * levelsAboveBase;
        }

        OnLevelChanged(CurrentLevel);
    }

    protected void ExecuteHit(GameObject targetObject, IHittable hittable, Vector2 direction, HitSourceType sourceType)
    {
        ExecuteHitInternal(targetObject, hittable, direction, sourceType, isExtraHit: false);
    }

    void ExecuteHitInternal(GameObject targetObject, IHittable hittable, Vector2 direction, HitSourceType sourceType, bool isExtraHit)
    {
        float multiplier = eventHub != null ? eventHub.GetDamageMultiplier(targetObject, sourceType) : 1f;
        float finalDamage = stats.EffectiveAttackDamage * multiplier;
        float knockback = stats.EffectiveKnockbackForce * stats.EffectiveAttackSpeed;

        var hit = new HitInfo(owner, targetObject, finalDamage, direction * knockback, sourceType);

        hittable.ReceiveHit(hit);
        OnHitDealt?.Invoke(hit);
        eventHub.ReportHitDealt(hit);

        if (!isExtraHit && eventHub != null && eventHub.AnyExtraHitTriggered(targetObject, sourceType))
            ExecuteHitInternal(targetObject, hittable, direction, sourceType, isExtraHit: true);
    }

    void HandleTriggerEnterInternal(Collider2D other)
    {
        if (!other.TryGetComponent(out IHittable hittable))
            return;
        HandleValidHit(other, hittable);
    }

    protected abstract void HandleValidHit(Collider2D other, IHittable hittable);
    protected virtual void OnAwake() { }
    protected virtual void OnInitialize() { }
    protected virtual void OnLevelChanged(int level) { }
    protected virtual void OnWeaponDestroy() { }
}
