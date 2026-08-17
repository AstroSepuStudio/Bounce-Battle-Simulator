using UnityEngine;

public enum SpearState { Seeking, Charging, Lunging, Cooldown }

public class W_Spear : WeaponBase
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
    [SerializeField] Collider2D weaponCollider;
    [SerializeField] float chargeDuration = 0.6f;
    [SerializeField] float lungeDuration = 0.25f;
    [SerializeField] float minLungeSpeed = 4f;
    [SerializeField] float maxLungeSpeed = 20f;
    [SerializeField] float cooldownDuration = 0.8f;

    Rigidbody2D ownerRb;
    SpearState state;
    float stateTimer;
    float stateDuration;
    Transform target;
    Vector2 lungeDirection;
    Vector2 lungeTargetPosition;
    Vector3 pivotRestLocalPosition;
    Vector3 pivotRetractStartPosition;
    BounceBallComponent ownerBounce;

    protected override void OnAwake()
    {
        weaponCollider.enabled = false;
        pivotRestLocalPosition = pivot.localPosition;
    }

    protected override void OnInitialize()
    {
        ownerRb = owner.GetComponent<Rigidbody2D>();
        ownerBounce = owner.GetComponent<BounceBallComponent>();
        ChangeState(SpearState.Seeking);
    }

    void Update()
    {
        if (StopWeapon) return;
        stateTimer -= Time.deltaTime;

        switch (state)
        {
            case SpearState.Seeking: TickSeeking(); break;
            case SpearState.Charging: TickCharging(); break;
            case SpearState.Lunging: TickLunging(); break;
            case SpearState.Cooldown: TickCooldown(); break;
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
        transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, rotationSpeedDegrees * Time.deltaTime * stats.EffectiveAttackSpeed);

        float progress = 1f - Mathf.Clamp01(stateTimer / stateDuration);
        float amplitude = shakeMaxAmplitude * progress;
        float shakeX = (Mathf.PerlinNoise(Time.time * shakeFrequency, 0f) - 0.5f) * 2f * amplitude;
        pivot.localPosition = pivotRestLocalPosition + Vector3.right * shakeX;

        if (stateTimer <= 0f)
        {
            lungeDirection = transform.up;
            lungeTargetPosition = target.position;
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
        float retractT = Mathf.Clamp01(progress / (pivotRetractDuration / stateDuration));
        pivot.localPosition = Vector3.Lerp(pivotRetractStartPosition, pivotRestLocalPosition, pivotRetractCurve.Evaluate(retractT));

        if (stateTimer <= 0f)
            ChangeState(SpearState.Seeking);
    }

    void ChangeState(SpearState next)
    {
        state = next;
        switch (next)
        {
            case SpearState.Charging:
                stateDuration = chargeDuration / stats.EffectiveAttackSpeed;
                stateTimer = stateDuration;
                break;

            case SpearState.Lunging:
                Vector2 dir = (target.position - transform.position).normalized;
                transform.up = dir;
                stateDuration = lungeDuration;
                stateTimer = stateDuration;
                weaponCollider.enabled = true;
                ownerBounce.SetTemporaryIgnoreCollisions(true);

                float distance = Vector2.Distance(transform.position, lungeTargetPosition);
                float requiredSpeed = Mathf.Clamp(distance / lungeDuration, minLungeSpeed, maxLungeSpeed);
                ownerRb.linearVelocity = lungeDirection * requiredSpeed;
                break;

            case SpearState.Cooldown:
                weaponCollider.enabled = false;
                ownerBounce.SetTemporaryIgnoreCollisions(false);
                pivotRetractStartPosition = pivot.localPosition;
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
        if (StopWeapon) return;
        if (state != SpearState.Lunging)
            return;

        ExecuteHit(hittable.GetBall(), hittable, lungeDirection, HitSourceType.Melee);
    }

    protected override void OnStopWeapon() { }
    protected override void OnResumeWeapon() { }
}
