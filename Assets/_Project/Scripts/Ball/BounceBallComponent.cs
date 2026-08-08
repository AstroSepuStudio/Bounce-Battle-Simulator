using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BallHealth))]
public class BounceBallComponent : MonoBehaviour, IHittable
{
    [SerializeField] bool debugSpeed = false;
    [SerializeField] TextMeshPro speedTxt;
    [SerializeField] string normalLayerName = "Ball";
    [SerializeField] string knockedLayerName = "BallKnocked";

    Rigidbody2D rb;
    BallHealth health;
    CharacterStats stats;
    Vector2 preCollisionVelocity;
    float vulnerableTimer;
    int normalLayer;
    int knockedLayer;
    bool isKnockedLayer;
    bool hasLaunched;
    float baseMass;

    public event Action<HitInfo> OnHitReceived;

    public bool IsVulnerable => vulnerableTimer > 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<BallHealth>();
        stats = health.Stats;
        baseMass = rb.mass;

        normalLayer = LayerMask.NameToLayer(normalLayerName);
        knockedLayer = LayerMask.NameToLayer(knockedLayerName);
        health.OnStatsInitialized += HandleStatsInitialized;
    }

    public void SetTemporaryIgnoreCollisions(bool ignore)
    {
        SetKnockedLayer(ignore);
    }

    void OnDestroy()
    {
        health.OnStatsInitialized -= HandleStatsInitialized;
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
        Launch();
    }

    void Launch()
    {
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
        float impactSpeed = preCollisionVelocity.magnitude;

        if (collision.gameObject.CompareTag("Wall") && IsVulnerable)
        {
            float damage = impactSpeed * stats.DamagePerSpeedUnit;
            var hit = new HitInfo(gameObject, gameObject, damage, Vector2.zero, HitSourceType.WallImpact);
            health.ApplyDamage(hit);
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
                health.ApplyDamage(hit);
            return;
        }

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(hit.KnockbackImpulse, ForceMode2D.Impulse);

        float knockRatio = Mathf.Clamp01(hit.KnockbackImpulse.magnitude / stats.VulnerabilityReferenceSpeed);
        vulnerableTimer = Mathf.Lerp(stats.MinVulnerabilityDuration, stats.MaxVulnerabilityDuration, knockRatio);

        SetKnockedLayer(true);

        OnHitReceived?.Invoke(hit);

        if (hit.Damage > 0)
            health.ApplyDamage(hit);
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
