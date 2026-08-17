using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BallHealth))]
public class BounceBallComponent : MonoBehaviour, IHittable
{
    [SerializeField] BallRig ball;

    [SerializeField] bool debugSpeed = false;
    [SerializeField] TextMeshPro speedTxt;
    [SerializeField] string normalLayerName = "Ball";
    [SerializeField] string knockedLayerName = "BallKnocked";

    Rigidbody2D rb;
    CharacterStats stats;
    Vector2 preCollisionVelocity;
    float vulnerableTimer;
    int normalLayer;
    int knockedLayer;
    bool isKnockedLayer;
    bool hasLaunched;
    float baseMass;
    bool initialized;

    public event Action<HitInfo> OnHitReceived;

    public bool IsVulnerable => vulnerableTimer > 0f;

    public BallRig GetBall() => ball;

    void Awake() => InitializeBall();

    public void InitializeBall()
    {
        if (initialized) return;
        initialized = true;

        rb = GetComponent<Rigidbody2D>();
        stats = ball.Health.Stats;
        baseMass = rb.mass;

        normalLayer = LayerMask.NameToLayer(normalLayerName);
        knockedLayer = LayerMask.NameToLayer(knockedLayerName);
        ball.Health.OnStatsInitialized += HandleStatsInitialized;
    }

    public void SetTemporaryIgnoreCollisions(bool ignore)
    {
        SetKnockedLayer(ignore);
    }

    void OnDestroy()
    {
        ball.Health.OnStatsInitialized -= HandleStatsInitialized;
    }

    void Start()
    {
        if (!hasLaunched)
            Launch();

        if (debugSpeed)
            StartCoroutine(SpeedDebugCoroutine());
    }

    public void RefreshMass()
    {
        rb.mass = baseMass * stats.MassMultiplier;
    }

    void HandleStatsInitialized(CharacterStats newStats)
    {
        stats = newStats;
        baseMass = rb.mass;
        rb.linearVelocity = Vector3.zero;
        Launch();
    }

    void Launch()
    {
        if (rb == null) InitializeBall();

        hasLaunched = true;
        rb.linearVelocity = Vector2.zero;
        RefreshMass();
        Vector2 rand = UnityEngine.Random.insideUnitCircle.normalized;
        rb.AddForce(rand * stats.EffectiveCruiseSpeed, ForceMode2D.Impulse);
        vulnerableTimer = 0f;
        SetKnockedLayer(false);
    }

    IEnumerator SpeedDebugCoroutine()
    {
        while (true)
        {
            float speed = Mathf.Round(rb.linearVelocity.magnitude * 10) / 10;
            speedTxt.text = speed.ToString();
            yield return null;
        }
    }

    void FixedUpdate()
    {
        preCollisionVelocity = rb.linearVelocity;

        if (ball.StunLock.IsStunned)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (vulnerableTimer > 0f)
            vulnerableTimer -= Time.fixedDeltaTime;

        float currentSpeed = rb.linearVelocity.magnitude;
        if (currentSpeed > 0.01f && currentSpeed < stats.EffectiveCruiseSpeed)
        {
            float recoveredSpeed = Mathf.MoveTowards(currentSpeed, stats.EffectiveCruiseSpeed, stats.SpeedRecoveryRate * Time.fixedDeltaTime);
            rb.linearVelocity = rb.linearVelocity.normalized * recoveredSpeed;
        }

        if (isKnockedLayer && currentSpeed <= stats.EffectiveCruiseSpeed * stats.RelaxSpeedTolerance)
            SetKnockedLayer(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        ball.StatusEffects.HandleCollision(collision);

        float impactSpeed = preCollisionVelocity.magnitude;

        if (collision.gameObject.CompareTag("Wall") && IsVulnerable)
        {
            float damage = impactSpeed * stats.DamagePerSpeedUnit;
            var hit = new HitInfo(ball, ball, damage, Vector2.zero, HitSourceType.WallImpact, DamageElement.Physical, "Wall");
            ball.Health.ApplyDamage(hit);
        }

        if (rb.linearVelocity.magnitude >= stats.EffectiveCruiseSpeed * (1 + stats.BounceSpeedLoss))
            rb.linearVelocity *= 1f - stats.BounceSpeedLoss;
    }

    public void ReceiveHit(HitInfo hit)
    {
        if (stats.KnockbackImmune)
        {
            OnHitReceived?.Invoke(hit);
            if (hit.Damage > 0)
                ball.Health.ApplyDamage(hit);
            return;
        }

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(hit.KnockbackImpulse, ForceMode2D.Impulse);

        float knockRatio = Mathf.Clamp01(hit.KnockbackImpulse.magnitude / stats.VulnerabilityReferenceSpeed);
        vulnerableTimer = Mathf.Lerp(stats.MinVulnerabilityDuration, stats.MaxVulnerabilityDuration, knockRatio);

        SetKnockedLayer(true);

        OnHitReceived?.Invoke(hit);

        if (hit.Damage > 0)
            ball.Health.ApplyDamage(hit);
    }

    void SetKnockedLayer(bool knocked)
    {
        isKnockedLayer = knocked;
        gameObject.layer = knocked ? knockedLayer : normalLayer;
    }

    public void ApplyPullForce(Vector2 direction, float force)
    {
        if (stats.KnockbackImmune)
            return;

        rb.AddForce(direction * force, ForceMode2D.Force);
    }
}
