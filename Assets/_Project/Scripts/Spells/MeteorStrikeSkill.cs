using CartoonFX;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MeteorStrikeSkill : SpellSkill
{
    [SerializeField] StatusEffectSO burnSO;

    [SerializeField] float impactDamageBase = 5f;
    [SerializeField] float impactDamageAtMax = 20f;
    [SerializeField] float impactRadius = 3f;
    [SerializeField] float impactKnockback = 8f;
    [SerializeField] float impactDelay = 1f;
    [SerializeField] LayerMask targetLayers;

    [Header("Burning Zone")]
    [SerializeField] float zoneDuration = 5f;
    [SerializeField] float zoneDamagePerSecond = 4f;
    [SerializeField] float zoneTicksPerSecond = 4f;

    [Header("Indicators")]
    [SerializeField] Transform impactIndicator;
    [SerializeField] Transform effectsParent;
    [SerializeField] ParticleSystem meteorParticles;
    [SerializeField] CFXR_Effect impactCFXREffect;
    [SerializeField] ParticleSystem impactParticles;
    [SerializeField] ParticleSystem aoeParticles;
    [SerializeField] SpriteRenderer aoeCircle;

    [SerializeField] Vector2 fallStartOffset = new(4f, 4f);
    [SerializeField] AnimationCurve fallCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    bool CreatesBurningZone => CurrentLevel >= Data.MaxLevel;

    float EffectiveImpactDamage =>
        Mathf.Lerp(impactDamageBase, impactDamageAtMax, (float)(CurrentLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

    protected override void OnEquip(int level)
    {
        effectsParent.SetParent(null);
        impactIndicator.SetParent(null, worldPositionStays: true);
        impactIndicator.gameObject.SetActive(false);
    }

    protected override void OnShowCastPreview()
    {
        if (impactIndicator == null)
            return;

        impactIndicator.gameObject.SetActive(true);
        UpdateIndicator(CastPosition);
    }

    protected override void OnUpdateCastPreview(Vector2 worldPosition)
    {
        UpdateIndicator(worldPosition);
    }

    protected override void OnHideCastPreview()
    {
        if (impactIndicator != null)
            impactIndicator.gameObject.SetActive(false);
    }

    void UpdateIndicator(Vector2 worldPosition)
    {
        if (impactIndicator == null)
            return;

        impactIndicator.position = worldPosition;
        impactIndicator.localScale = new Vector3(impactRadius, impactRadius, 1f);
    }

    protected override void OnActivate()
    {
        effectsParent.position = CastPosition;
        effectsParent.localScale = new Vector3(impactRadius, impactRadius, 1f);
        StartCoroutine(ImpactRoutine(CastPosition, EffectiveImpactDamage, CreatesBurningZone));
    }

    IEnumerator ImpactRoutine(Vector2 center, float damage, bool spawnZone)
    {
        meteorParticles.Play();
        Transform meteorVisual = meteorParticles.transform;

        Vector2 startPosition = center + fallStartOffset;
        if (meteorVisual != null)
            meteorVisual.position = startPosition;

        float t = 0f;
        while (t < impactDelay)
        {
            t += Time.deltaTime;
            float progress = fallCurve.Evaluate(Mathf.Clamp01(t / impactDelay));

            if (meteorVisual != null)
                meteorVisual.position = Vector2.Lerp(startPosition, center, progress);

            yield return null;
        }

        if (meteorVisual != null)
            meteorVisual.position = center;

        meteorParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        impactParticles.gameObject.SetActive(true);
        impactParticles.Play();

        StartCoroutine(DisableImpactParticles());

        DealImpactDamage(center, damage);

        if (spawnZone)
            yield return BurningZoneRoutine(center);
    }

    IEnumerator DisableImpactParticles()
    {
        yield return new WaitForSeconds(1.5f);

        impactParticles.gameObject.SetActive(false);
    }

    void DealImpactDamage(Vector2 center, float damage)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, impactRadius, targetLayers);

        foreach (var hit in hits)
        {
            if (hit.gameObject == Context.Owner || hit.transform.IsChildOf(Context.Owner.transform))
                continue;
            if (hit.CompareTag(Context.Owner.tag))
                continue;
            if (!hit.TryGetComponent(out IHittable hittable))
                continue;

            Vector2 pushDirection = ((Vector2)hit.transform.position - center).normalized;
            var hitInfo = new HitInfo(Context, hittable.GetBall(), 
                damage, pushDirection * impactKnockback, HitSourceType.Spell, DamageElement.Fire, Data.SpellName);
            hittable.ReceiveHit(hitInfo);

            IgniteTarget(hittable.GetBall(), Context);
        }
    }

    IEnumerator BurningZoneRoutine(Vector2 center)
    {
        aoeCircle.enabled = true;
        aoeParticles.Play();

        float tickInterval = 1f / zoneTicksPerSecond;
        float damagePerTick = zoneDamagePerSecond * tickInterval;
        float elapsed = 0f;
        HashSet<BallRig> tickedThisFrame = new();

        while (elapsed < zoneDuration)
        {
            yield return new WaitForSeconds(tickInterval);
            elapsed += tickInterval;
            tickedThisFrame.Clear();

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, impactRadius, targetLayers);
            foreach (var hit in hits)
            {
                if (hit.gameObject == Context.Owner || hit.transform.IsChildOf(Context.Owner.transform))
                    continue;
                if (hit.CompareTag(Context.Owner.tag))
                    continue;

                BallRig target = hit.GetComponentInParent<BallRig>();
                if (target == null || tickedThisFrame.Contains(target))
                    continue;

                tickedThisFrame.Add(target);
                var hitInfo = new HitInfo(Context, target, damagePerTick, Vector2.zero, HitSourceType.DOT, DamageElement.Fire, Data.SpellName);
                target.Health.ApplyDamage(hitInfo);

                IgniteTarget(target, Context);
            }
        }

        aoeCircle.enabled = false;
        aoeParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    void IgniteTarget(BallRig targetObject, BallRig source)
    {
        if (burnSO == null)
            return;

        targetObject.StatusEffects.ApplyEffect(burnSO, source);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float dmgFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(impactDamageBase, impactDamageAtMax, (float)(fromLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));
        float dmgTo = Mathf.Lerp(impactDamageBase, impactDamageAtMax, (float)(toLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

        string text = $"Summons a meteor dealing {DescriptionFormat.ValueRange(dmgFrom, dmgTo)} damage to all targets in the impact zone.";

        if (toLevel >= Data.MaxLevel)
            text += $"\n\n<b>- Max Level -</b>\nLeaves a burning zone dealing {zoneDamagePerSecond:0.#} damage/s for {zoneDuration:0.#}s.";

        return text;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(CastPosition, impactRadius);
    }
}
