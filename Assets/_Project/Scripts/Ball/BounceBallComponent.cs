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

    CharacterStats Stats => ball.Health.Stats;

    Vector2 preCollisionVelocity;
    float vulnerableTimer;
    int normalLayer;
    int knockedLayer;
    bool isKnockedLayer;
    float baseMass;
    bool initialized;

    public event Action<HitInfo> OnHitReceived;

    public bool IsVulnerable => vulnerableTimer > 0f;

    Rigidbody2D Rb => ball.RigidBody;

    public BallRig GetBall() => ball;

    public void InitializeBall()
    {
        if (!initialized)
        {
            initialized = true;
            normalLayer = LayerMask.NameToLayer(normalLayerName);
            knockedLayer = LayerMask.NameToLayer(knockedLayerName);
        }

        baseMass = Rb.mass;
        Rb.linearVelocity = Vector3.zero;

        Launch();
    }

    public void SetTemporaryIgnoreCollisions(bool ignore)
    {
        SetKnockedLayer(ignore);
    }

    void Start()
    {
        if (debugSpeed)
            StartCoroutine(SpeedDebugCoroutine());
    }

    public void ResetMass()
    {
        Rb.mass = baseMass;
    }

    public void RefreshMass()
    {
        Rb.mass = baseMass * Stats.MassMultiplier;
    }

    void Launch()
    {
        if (Rb == null) InitializeBall();

        Rb.linearVelocity = Vector2.zero;
        RefreshMass();
        Vector2 rand = UnityEngine.Random.insideUnitCircle.normalized;
        Rb.AddForce(rand * Stats.EffectiveCruiseSpeed, ForceMode2D.Impulse);
        vulnerableTimer = 0f;
        SetKnockedLayer(false);
    }

    IEnumerator SpeedDebugCoroutine()
    {
        while (true)
        {
            float speed = Mathf.Round(Rb.linearVelocity.magnitude * 10) / 10;
            speedTxt.text = speed.ToString();
            yield return null;
        }
    }

    void FixedUpdate()
    {
        preCollisionVelocity = Rb.linearVelocity;

        if (ball.StunLock.IsStunned)
        {
            Rb.linearVelocity = Vector2.zero;
            return;
        }

        if (vulnerableTimer > 0f)
            vulnerableTimer -= Time.fixedDeltaTime;

        float currentSpeed = Rb.linearVelocity.magnitude;
        if (currentSpeed > 0.01f && currentSpeed < Stats.EffectiveCruiseSpeed)
        {
            float recoveredSpeed = Mathf.MoveTowards(currentSpeed, Stats.EffectiveCruiseSpeed, Stats.SpeedRecoveryRate * Time.fixedDeltaTime);
            Rb.linearVelocity = Rb.linearVelocity.normalized * recoveredSpeed;
        }

        if (isKnockedLayer && currentSpeed <= Stats.EffectiveCruiseSpeed * Stats.RelaxSpeedTolerance)
            SetKnockedLayer(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        ball.StatusEffects.HandleCollision(collision);

        float impactSpeed = preCollisionVelocity.magnitude;

        if (collision.gameObject.CompareTag("Wall") && IsVulnerable)
        {
            float damage = impactSpeed * Stats.DamagePerSpeedUnit;
            var hit = new HitInfo(ball, ball, damage, Vector2.zero, HitSourceType.WallImpact, DamageElement.Physical, "Wall");
            ball.Health.ApplyDamage(hit);
        }

        if (Rb.linearVelocity.magnitude >= Stats.EffectiveCruiseSpeed * (1 + Stats.BounceSpeedLoss))
            Rb.linearVelocity *= 1f - Stats.BounceSpeedLoss;
    }

    public void ReceiveHit(HitInfo hit)
    {
        if (Stats.KnockbackImmune)
        {
            OnHitReceived?.Invoke(hit);
            if (hit.Damage > 0)
                ball.Health.ApplyDamage(hit);
            return;
        }

        Vector2 preV = Rb.linearVelocity * hit.KnockbackImpulse.normalized;
        Rb.linearVelocity = Vector2.zero;
        Rb.AddForce(hit.KnockbackImpulse + preV, ForceMode2D.Impulse);

        float knockRatio = Mathf.Clamp01(hit.KnockbackImpulse.magnitude / Stats.VulnerabilityReferenceSpeed);
        vulnerableTimer = Mathf.Lerp(Stats.MinVulnerabilityDuration, Stats.MaxVulnerabilityDuration, knockRatio);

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
        if (Stats.KnockbackImmune)
            return;

        Rb.AddForce(direction * force, ForceMode2D.Force);
    }
}
