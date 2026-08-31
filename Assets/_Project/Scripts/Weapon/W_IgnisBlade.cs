using UnityEngine;

public enum IgnisBladeState { Seeking, WindUp, Swinging, Cooldown }

public class W_IgnisBlade : WeaponBase
{
    [Header("Targeting")]
    [SerializeField] float detectionRange = 6f;
    [SerializeField] float swingRange = 2f;
    [SerializeField] LayerMask targetLayers;
    [SerializeField] float rotationSpeedDegrees = 360f;

    [Header("Main Sword")]
    [SerializeField] Transform mainPivot;
    [SerializeField] Collider2D mainCollider;
    [SerializeField] float mainRestAngle = 135f;

    [Header("Fire Sword")]
    [SerializeField] Transform fireSwordPivot;
    [SerializeField] Collider2D fireSwordCollider;
    [SerializeField] TriggerEventCaster fireSwordTriggerCaster;
    [SerializeField] float fireRestAngle = -135f;

    [Header("Centering")]
    [Tooltip("0 = pivots stay at their original transform position. 1 = pulled all the way to the weapon's origin.")]
    [SerializeField, Range(0f, 1f)] float centerPull = 0f;

    [Header("Wind Up")]
    [SerializeField] float windUpDuration = 0.08f;
    [Tooltip("Added to the rest angle for the anticipation pose. Mirrored (subtracted) for the fire sword, since it swings the opposite direction.")]
    [SerializeField] float windUpAngleOffset = -25f;
    [SerializeField] float windUpForwardDistance = 0.25f;
    [SerializeField] AnimationCurve windUpCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Swing")]
    [SerializeField] float swingAngle = 180f;
    [SerializeField] float swingDuration = 0.25f;
    [SerializeField] AnimationCurve swingCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Return")]
    [SerializeField] float cooldownDuration = 1f;
    [SerializeField] AnimationCurve returnCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Burn")]
    [SerializeField] StatusEffectSO burnSE;
    [SerializeField] float burnChanceBase = 0.10f;
    [SerializeField] float burnChanceAtMax = 1.00f;

    IgnisBladeState state;
    float stateTimer;
    float stateDuration;
    Transform target;
    bool isMaxLevel;
    float burnChance;

    Quaternion mainReturnStart;
    Quaternion fireReturnStart;
    Quaternion mainRestRotation;
    Quaternion fireRestRotation;

    float mainWindUpAngle;
    float fireWindUpAngle;
    Vector3 mainRestLocalPosition;
    Vector3 fireRestLocalPosition;
    Vector3 mainWindUpLocalPosition;
    Vector3 fireWindUpLocalPosition;
    Vector3 mainPositionReturnStart;
    Vector3 firePositionReturnStart;

    protected override void OnAwake()
    {
        mainCollider.enabled = false;

        if (fireSwordCollider != null)
            fireSwordCollider.enabled = false;

        if (fireSwordTriggerCaster != null)
            fireSwordTriggerCaster.OnTriggerEnter += HandleFireSwordTriggerEnter;

        mainRestRotation = Quaternion.Euler(0, 0, mainRestAngle);
        fireRestRotation = Quaternion.Euler(0, 0, fireRestAngle);

        mainWindUpAngle = mainRestAngle + windUpAngleOffset;
        fireWindUpAngle = fireRestAngle - windUpAngleOffset;

        ApplyCenterPull();

        mainWindUpLocalPosition = mainRestLocalPosition + Vector3.up * windUpForwardDistance;
        if (fireSwordPivot != null)
            fireWindUpLocalPosition = fireRestLocalPosition + Vector3.up * windUpForwardDistance;
    }

    void ApplyCenterPull()
    {
        mainRestLocalPosition = Vector3.Lerp(mainPivot.localPosition, Vector3.zero, centerPull);
        mainPivot.localPosition = mainRestLocalPosition;

        if (fireSwordPivot != null)
        {
            fireRestLocalPosition = Vector3.Lerp(fireSwordPivot.localPosition, Vector3.zero, centerPull);
            fireSwordPivot.localPosition = fireRestLocalPosition;
        }
    }

    protected override void OnInitialize()
    {
        if (fireSwordTriggerCaster != null)
            fireSwordTriggerCaster.SetIgnoreRoot(owner);

        ChangeState(IgnisBladeState.Seeking);
    }

    protected override void OnLevelChanged(int level)
    {
        int maxLevel = data != null ? data.MaxLevel : level;
        isMaxLevel = level >= maxLevel;

        burnChance = Mathf.Lerp(burnChanceBase, burnChanceAtMax, (float)(level - 1) / Mathf.Max(1, maxLevel - 1));

        fireSwordPivot.gameObject.SetActive(isMaxLevel);
    }

    void Update()
    {
        if (StopWeapon) return;
        stateTimer -= Time.deltaTime;

        if (state != IgnisBladeState.Swinging && state != IgnisBladeState.WindUp)
        {
            target = FindNearestTarget();
            if (target != null && target.gameObject.activeInHierarchy)
                RotateTowardsTarget();
        }

        switch (state)
        {
            case IgnisBladeState.Seeking: TickSeeking(); break;
            case IgnisBladeState.WindUp: TickWindUp(); break;
            case IgnisBladeState.Swinging: TickSwinging(); break;
            case IgnisBladeState.Cooldown: TickCooldown(); break;
        }
    }

    void TickSeeking()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
            return;

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance <= swingRange)
            ChangeState(IgnisBladeState.WindUp);
    }

    void RotateTowardsTarget()
    {
        Vector2 dir = (target.position - transform.position).normalized;
        Quaternion desiredRotation = Quaternion.FromToRotation(Vector3.up, dir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, rotationSpeedDegrees * Time.deltaTime * stats.EffectiveAttackSpeed);
    }

    void TickWindUp()
    {
        float progress = windUpCurve.Evaluate(1f - Mathf.Clamp01(stateTimer / stateDuration));

        float mainAngle = Mathf.Lerp(mainRestAngle, mainWindUpAngle, progress);
        mainPivot.localRotation = Quaternion.Euler(0, 0, mainAngle);
        mainPivot.localPosition = Vector3.Lerp(mainRestLocalPosition, mainWindUpLocalPosition, progress);

        if (isMaxLevel && fireSwordPivot != null)
        {
            float fireAngle = Mathf.Lerp(fireRestAngle, fireWindUpAngle, progress);
            fireSwordPivot.localRotation = Quaternion.Euler(0, 0, fireAngle);
            fireSwordPivot.localPosition = Vector3.Lerp(fireRestLocalPosition, fireWindUpLocalPosition, progress);
        }

        if (stateTimer <= 0f)
            ChangeState(IgnisBladeState.Swinging);
    }

    void TickSwinging()
    {
        float progress = swingCurve.Evaluate(1f - Mathf.Clamp01(stateTimer / stateDuration));
        float mainAngle = Mathf.Lerp(mainWindUpAngle, mainRestAngle + swingAngle, progress);
        mainPivot.localRotation = Quaternion.Euler(0, 0, mainAngle);

        if (isMaxLevel && fireSwordPivot != null)
        {
            float fireAngle = Mathf.Lerp(fireWindUpAngle, fireRestAngle - swingAngle, progress);
            fireSwordPivot.localRotation = Quaternion.Euler(0, 0, fireAngle);
        }

        if (stateTimer <= 0f)
            ChangeState(IgnisBladeState.Cooldown);
    }

    void TickCooldown()
    {
        float progress = returnCurve.Evaluate(1f - Mathf.Clamp01(stateTimer / stateDuration));

        mainPivot.localRotation = Quaternion.Slerp(mainReturnStart, mainRestRotation, progress);
        mainPivot.localPosition = Vector3.Lerp(mainPositionReturnStart, mainRestLocalPosition, progress);

        if (isMaxLevel && fireSwordPivot != null)
        {
            fireSwordPivot.localRotation = Quaternion.Slerp(fireReturnStart, fireRestRotation, progress);
            fireSwordPivot.localPosition = Vector3.Lerp(firePositionReturnStart, fireRestLocalPosition, progress);
        }

        if (stateTimer <= 0f)
            ChangeState(IgnisBladeState.Seeking);
    }

    void ChangeState(IgnisBladeState next)
    {
        state = next;
        switch (next)
        {
            case IgnisBladeState.Seeking:
                mainPivot.localRotation = mainRestRotation;
                mainPivot.localPosition = mainRestLocalPosition;
                if (fireSwordPivot != null)
                {
                    fireSwordPivot.localRotation = fireRestRotation;
                    fireSwordPivot.localPosition = fireRestLocalPosition;
                }
                break;

            case IgnisBladeState.WindUp:
                stateDuration = windUpDuration / stats.EffectiveAttackSpeed;
                stateTimer = stateDuration;
                break;

            case IgnisBladeState.Swinging:
                stateDuration = swingDuration / stats.EffectiveAttackSpeed;
                stateTimer = stateDuration;
                mainCollider.enabled = true;
                if (isMaxLevel && fireSwordCollider != null)
                    fireSwordCollider.enabled = true;
                break;

            case IgnisBladeState.Cooldown:
                mainCollider.enabled = false;
                if (fireSwordCollider != null)
                    fireSwordCollider.enabled = false;

                mainReturnStart = mainPivot.localRotation;
                mainPositionReturnStart = mainPivot.localPosition;
                if (fireSwordPivot != null)
                {
                    fireReturnStart = fireSwordPivot.localRotation;
                    firePositionReturnStart = fireSwordPivot.localPosition;
                }

                stateDuration = cooldownDuration / stats.EffectiveAttackSpeed;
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
            if (hit.gameObject == owner || hit.transform.IsChildOf(owner.transform) || hit.CompareTag(owner.tag))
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

    protected override void HandleValidHit(IHittable hittable)
    {
        if (StopWeapon || state != IgnisBladeState.Swinging) return;

        BallRig target = hittable.GetBall();
        ExecuteHit(target, hittable, mainPivot.up, HitSourceType.Melee);
        TryApplyBurn(target);
    }

    void HandleFireSwordTriggerEnter(Collider2D other)
    {
        if (StopWeapon || state != IgnisBladeState.Swinging) return;
        if (!isMaxLevel) return;
        if (!other.TryGetComponent(out IHittable hittable)) return;

        BallRig target = hittable.GetBall();
        ExecuteHit(target, hittable, fireSwordPivot.up, HitSourceType.Melee, DamageElement.Fire);
        TryApplyBurn(target);
    }

    void TryApplyBurn(BallRig target)
    {
        if (burnSE == null || target == null) return;
        if (Random.value <= burnChance)
            target.StatusEffects.ApplyEffect(burnSE, owner);
    }

    protected override void OnStopWeapon() { }
    protected override void OnResumeWeapon() { }

    protected override void OnWeaponDestroy()
    {
        if (fireSwordTriggerCaster != null)
            fireSwordTriggerCaster.OnTriggerEnter -= HandleFireSwordTriggerEnter;
    }
}