using System;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour, IWeapon
{
    [SerializeField] protected TriggerEventCaster triggerCaster;

    protected CharacterStats stats;
    protected GameObject owner;
    protected WeaponEventHub eventHub;
    protected WeaponDataSO data;

    float baselineAttackDamage;
    float baselineKnockbackForce;
    float baselineAttackSpeed;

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

        baselineAttackDamage = stats.AttackDamage;
        baselineKnockbackForce = stats.KnockbackForce;
        baselineAttackSpeed = stats.AttackSpeed;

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
            stats.AttackDamage = baselineAttackDamage + data.attackDamagePerLevel * levelsAboveBase;
            stats.KnockbackForce = baselineKnockbackForce + data.knockbackForcePerLevel * levelsAboveBase;
            stats.AttackSpeed = baselineAttackSpeed + data.attackSpeedPerLevel * levelsAboveBase;
        }

        OnLevelChanged(CurrentLevel);
    }

    protected void ExecuteHit(GameObject targetObject, IHittable hittable, Vector2 direction, HitSourceType sourceType)
    {
        float multiplier = eventHub != null ? eventHub.GetDamageMultiplier(targetObject, sourceType) : 1f;
        float finalDamage = stats.AttackDamage * multiplier;
        float knockback = stats.KnockbackForce * stats.AttackSpeed;

        var hit = new HitInfo(owner, targetObject, finalDamage, direction * knockback, sourceType);

        hittable.ReceiveHit(hit);
        OnHitDealt?.Invoke(hit);
        eventHub?.ReportHitDealt(hit);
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
