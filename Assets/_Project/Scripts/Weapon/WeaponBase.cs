using System;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour, IWeapon
{
    [SerializeField] protected TriggerEventCaster triggerCaster;

    protected CharacterStats stats;
    protected BallRig owner;
    protected WeaponEventHub eventHub;
    protected WeaponDataSO data;

    public int CurrentLevel { get; private set; } = 1;
    public event Action<HitInfo> OnHitDealt;
    public bool StopWeapon { get; private set; } = false;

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

    public void Initialize(WeaponDataSO weaponData, CharacterStats runtimeStats, BallRig weaponOwner, int level = 1)
    {
        data = weaponData;
        stats = runtimeStats;
        owner = weaponOwner;
        eventHub = owner.GetComponent<WeaponEventHub>();
        triggerCaster.SetIgnoreRoot(owner);

        OnInitialize();
        ApplyLevel(level);
    }

    public void SetStopWeapon(bool stop)
    {
        if (StopWeapon == stop) return;
        StopWeapon = stop;

        if (stop)
            OnStopWeapon();
        else
            OnResumeWeapon();
    }

    public void ApplyLevel(int level)
    {
        int maxLevel = data != null ? data.MaxLevel : 10;
        CurrentLevel = Mathf.Clamp(level, 1, maxLevel);
        int levelsAboveBase = CurrentLevel - 1;

        if (data != null)
        {
            stats.AttackDamageMultiplier = 1f + data.AttackDamagePerLevel * levelsAboveBase;
            stats.KnockbackForceMultiplier = 1f + data.KnockbackForcePerLevel * levelsAboveBase;
            stats.AttackSpeedMultiplier = 1f + data.AttackSpeedPerLevel * levelsAboveBase;
        }

        OnLevelChanged(CurrentLevel);
    }

    protected void ExecuteHit(BallRig ball, IHittable hittable, Vector2 direction, HitSourceType sourceType, DamageElement? elementOverride = null)
    {
        ExecuteHitInternal(ball, hittable, direction, sourceType, isExtraHit: false, elementOverride);
    }

    void ExecuteHitInternal(BallRig target, IHittable hittable, Vector2 direction, HitSourceType sourceType, bool isExtraHit, DamageElement? elementOverride = null)
    {
        float multiplier = eventHub != null ? eventHub.GetDamageMultiplier(target, sourceType) : 1f;
        float finalDamage = stats.EffectiveAttackDamage * multiplier;
        float knockback = stats.EffectiveKnockbackForce * stats.EffectiveAttackSpeed;

        DamageElement element = elementOverride ?? data.Element;
        bool isCrit = false;

        if (element == DamageElement.Physical && stats.CritChance > 0f && UnityEngine.Random.Range(0, 100f) < stats.CritChance)
        {
            isCrit = true;
            finalDamage *= stats.CritDamageMultiplier;
        }

        bool execute = eventHub != null && eventHub.ShouldExecute(target, sourceType);
        if (execute)
        {
            finalDamage = Mathf.Max(finalDamage, target.Health.CurrentHP);
            element = DamageElement.True;
            Debug.Log($"{target.gameObject.name} is beign executed");
        }

        var hit = new HitInfo(owner, target, finalDamage, direction * knockback, sourceType, element, "Weapon", isCrit);

        hittable.ReceiveHit(hit);
        OnHitDealt?.Invoke(hit);
        eventHub.ReportHitDealt(hit);

        if (!isExtraHit && eventHub != null && eventHub.AnyExtraHitTriggered(target, sourceType))
            ExecuteHitInternal(target, hittable, direction, sourceType, isExtraHit: true, elementOverride);
    }

    void HandleTriggerEnterInternal(Collider2D other)
    {
        if (!other.TryGetComponent(out IHittable hittable))
            return;
        HandleValidHit(hittable);
    }

    protected abstract void HandleValidHit(IHittable hittable);
    protected abstract void OnStopWeapon();
    protected abstract void OnResumeWeapon();
    protected virtual void OnAwake() { }
    protected virtual void OnInitialize() { }
    protected virtual void OnLevelChanged(int level) { }
    protected virtual void OnWeaponDestroy() { }
}
