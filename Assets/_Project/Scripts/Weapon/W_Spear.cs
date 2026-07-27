using System;
using UnityEngine;

public enum SpearState { Seeking, Charging, Lunging, Cooldown }

public class W_Spear : MonoBehaviour, IWeapon
{
    [Header("Targeting")]
    [SerializeField] float detectionRange = 6f;
    [SerializeField] LayerMask targetLayers;
    [SerializeField] float rotationSpeedDegrees = 360f;

    [Header("Pivot")]
    [SerializeField] Transform pivot;
    [SerializeField] float pivotForwardDistance = 1.5f;
    [SerializeField] AnimationCurve pivotExtendCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] float pivotRetractDuration = 0.2f;
    [SerializeField] AnimationCurve pivotRetractCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Charge Shake")]
    [SerializeField] float shakeMaxAmplitude = 0.08f;
    [SerializeField] float shakeFrequency = 25f;

    [Header("Charge & Lunge")]
    [SerializeField] TriggerEventCaster triggerCaster;
    [SerializeField] Collider2D weaponCollider;
    [SerializeField] float chargeDuration = 0.6f;
    [SerializeField] float lungeForce = 14f;
    [SerializeField] float lungeDuration = 0.25f;
    [SerializeField] float cooldownDuration = 0.8f;

    CharacterStats stats;
    GameObject owner;
    Rigidbody2D ownerRb;

    SpearState state;
    float stateTimer;
    float stateDuration;
    Transform target;
    Vector2 lungeDirection;
    Vector3 pivotRestLocalPosition;
    Vector3 pivotRetractStartPosition;

    public event Action<HitInfo> OnHitDealt;

    void Awake()
    {
        triggerCaster.OnTriggerEnter += HandleTriggerEnter;
        weaponCollider.enabled = false;
        pivotRestLocalPosition = pivot.localPosition;
    }

    void OnDestroy()
    {
        triggerCaster.OnTriggerEnter -= HandleTriggerEnter;
    }

    public void Initialize(CharacterStats weaponStats, GameObject weaponOwner)
    {
        stats = weaponStats;
        owner = weaponOwner;
        ownerRb = owner.GetComponent<Rigidbody2D>();
        triggerCaster.SetIgnoreRoot(owner);
        ChangeState(SpearState.Seeking);
    }

    void Update()
    {
        stateTimer -= Time.deltaTime;

        switch (state)
        {
            case SpearState.Seeking:
                TickSeeking();
                break;
            case SpearState.Charging:
                TickCharging();
                break;
            case SpearState.Lunging:
                TickLunging();
                break;
            case SpearState.Cooldown:
                TickCooldown();
                break;
        }
    }

    void TickSeeking()
    {
        target = FindNearestTarget();
        if (target != null)
            ChangeState(SpearState.Charging);
    }

    void TickCharging()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            ChangeState(SpearState.Seeking);
            return;
        }

        Vector2 dir = (target.position - transform.position).normalized;
        Quaternion desiredRotation = Quaternion.FromToRotation(Vector3.up, dir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, rotationSpeedDegrees * Time.deltaTime);

        float progress = 1f - Mathf.Clamp01(stateTimer / stateDuration);
        float amplitude = shakeMaxAmplitude * progress;
        float shakeX = (Mathf.PerlinNoise(Time.time * shakeFrequency, 0f) - 0.5f) * 2f * amplitude;
        pivot.localPosition = pivotRestLocalPosition + Vector3.right * shakeX;

        if (stateTimer <= 0f)
        {
            lungeDirection = transform.up;
            ChangeState(SpearState.Lunging);
        }
    }

    void TickLunging()
    {
        float progress = 1f - Mathf.Clamp01(stateTimer / stateDuration);
        float extend = pivotExtendCurve.Evaluate(progress) * pivotForwardDistance;
        pivot.localPosition = pivotRestLocalPosition + Vector3.up * extend;

        if (stateTimer <= 0f)
            ChangeState(SpearState.Cooldown);
    }

    void TickCooldown()
    {
        float progress = 1f - Mathf.Clamp01(stateTimer / stateDuration);
        if (progress <= 1f)
        {
            float retractT = Mathf.Clamp01(progress / (pivotRetractDuration / stateDuration));
            pivot.localPosition = Vector3.Lerp(pivotRetractStartPosition, pivotRestLocalPosition, pivotRetractCurve.Evaluate(retractT));
        }

        if (stateTimer <= 0f)
            ChangeState(SpearState.Seeking);
    }

    void ChangeState(SpearState next)
    {
        state = next;
        switch (next)
        {
            case SpearState.Charging:
                stateDuration = chargeDuration / stats.AttackSpeed;
                stateTimer = stateDuration;
                break;

            case SpearState.Lunging:
                stateDuration = lungeDuration;
                stateTimer = stateDuration;
                weaponCollider.enabled = true;
                ownerRb.linearVelocity = Vector2.zero;
                ownerRb.AddForce(lungeDirection * lungeForce * stats.AttackSpeed, ForceMode2D.Impulse);
                break;

            case SpearState.Cooldown:
                weaponCollider.enabled = false;
                pivotRetractStartPosition = pivot.localPosition;
                stateDuration = cooldownDuration / stats.AttackSpeed;
                stateTimer = stateDuration;
                break;
        }
    }

    Transform FindNearestTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRange, targetLayers);
        Transform nearest = null;
        float nearestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            if (hit.gameObject == owner || hit.transform.IsChildOf(owner.transform))
                continue;

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = hit.transform;
            }
        }

        return nearest;
    }

    void HandleTriggerEnter(Collider2D other)
    {
        if (state != SpearState.Lunging)
            return;

        if (!other.TryGetComponent(out IHittable hittable))
            return;

        float knockback = stats.KnockbackForce * stats.AttackSpeed;
        var hit = new HitInfo(owner, other.gameObject, stats.AttackDamage, lungeDirection * knockback, HitSourceType.Weapon);

        hittable.ReceiveHit(hit);
        OnHitDealt?.Invoke(hit);
    }
}
