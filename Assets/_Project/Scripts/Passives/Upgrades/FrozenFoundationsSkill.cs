using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrozenFoundationsSkill : PassiveSkill
{
    [SerializeField] float damagePerSecondBase = 1f;
    [SerializeField] float damagePerSecondAtMax = 6f;
    [SerializeField] int slowStacks = 1;
    [SerializeField] float zoneDuration = 2f;
    [SerializeField] float ticksPerSecond = 2f;
    [SerializeField] float radius = 3f;
    [SerializeField] float cooldown = 10f;
    [SerializeField] LayerMask targetLayers;
    [SerializeField] int vulnLvlUnlock = 6;
    [SerializeField] float radiusPercentPerLevel = 0.15f;

    [SerializeField] SlownessStatusEffectSO slownessSO;
    [SerializeField] IceVulnerabilityStatusEffectSO iceVulnerabilitySO;

    [SerializeField] Transform pulseIndicator;
    [SerializeField] SpriteRenderer circleRenderer;
    [SerializeField] ParticleSystem pulseParticles;
    [SerializeField] Color circleClr;

    float cooldownTimer;
    Coroutine zoneRoutine;

    bool AppliesVulnerability => CurrentLevel >= Data.MaxLevel || CurrentLevel >= vulnLvlUnlock;

    float EffectiveDamagePerSecond =>
        Mathf.Lerp(damagePerSecondBase, damagePerSecondAtMax, (float)(CurrentLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

    float EffectiveRadius => radius * (1f + radiusPercentPerLevel * (CurrentLevel - 1));
    float EffectiveCooldownReduction => Context.Health != null ? Context.Health.Stats.CooldownReductionPercent : 0f;
    public float CooldownDuration => cooldown * (1f - EffectiveCooldownReduction);

    public override bool ShowHudProgress => cooldownTimer > 0f;
    public override float HudProgressNormalized => cooldown > 0f ? Mathf.Clamp01(cooldownTimer / cooldown) : 0f;
    public override string HudValueText => cooldownTimer > 0f ? $"{cooldownTimer:0.0}s" : "";

    protected override void OnEquip(int level)
    {
        pulseIndicator.SetParent(null);
        pulseIndicator.gameObject.SetActive(false);
        cooldownTimer = CooldownDuration;
    }

    protected override void OnLevelUp(int previousLevel, int newLevel) { }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            cooldownTimer += CooldownDuration;
            TriggerZone();
        }
    }

    void TriggerZone()
    {
        Vector2 center = Context.Owner.transform.position;

        if (zoneRoutine != null)
            StopCoroutine(zoneRoutine);
        zoneRoutine = StartCoroutine(ZoneRoutine(center, EffectiveDamagePerSecond));

        if (pulseIndicator != null)
            ShowIndicator(center);
    }

    IEnumerator ZoneRoutine(Vector2 center, float damagePerSecond)
    {
        float tickInterval = 1f / ticksPerSecond;
        float damagePerTick = damagePerSecond * tickInterval;
        float elapsed = 0f;
        HashSet<BallRig> vulnerabilityAppliedThisCast = new();

        while (elapsed < zoneDuration)
        {
            yield return new WaitForSeconds(tickInterval);
            elapsed += tickInterval;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, targetLayers);
            foreach (var hit in hits)
            {
                if (hit.gameObject == Context.Owner || hit.transform.IsChildOf(Context.Owner.transform))
                    continue;
                if (hit.CompareTag(Context.Owner.tag))
                    continue;
                if (!hit.TryGetComponent(out BallRig targetRig))
                    continue;

                var hitInfo = new HitInfo(Context, targetRig, damagePerTick, Vector2.zero, HitSourceType.Spell, DamageElement.Ice, Data.PassiveName);
                targetRig.Health.ApplyDamage(hitInfo);

                if (slownessSO != null)
                    targetRig.StatusEffects.ApplyEffect(slownessSO, Context, slowStacks);

                if (AppliesVulnerability && iceVulnerabilitySO != null && vulnerabilityAppliedThisCast.Add(targetRig))
                    targetRig.StatusEffects.ApplyEffect(iceVulnerabilitySO, Context);
            }
        }

        zoneRoutine = null;
    }

    void ShowIndicator(Vector2 center)
    {
        StartCoroutine(IndicatorRoutine(center));
    }

    IEnumerator IndicatorRoutine(Vector2 center)
    {
        pulseIndicator.gameObject.SetActive(true);
        pulseIndicator.position = center;
        pulseIndicator.localScale = new Vector3(EffectiveRadius, EffectiveRadius, 1f);

        pulseParticles.Play();

        Color transparent = new(circleClr.r, circleClr.g, circleClr.b, 0);
        circleRenderer.color = transparent;

        float timer = 0;
        float quarter = zoneDuration / 4;

        while (timer < quarter)
        {
            float t = timer / quarter;
            circleRenderer.color = Color.Lerp(transparent, circleClr, t);

            timer += Time.deltaTime;
            yield return null;
        }

        circleRenderer.color = circleClr;

        while (timer < quarter * 3)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        pulseParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        timer = 0;
        while (timer < quarter)
        {
            float t = timer / quarter;
            circleRenderer.color = Color.Lerp(circleClr, transparent, t);

            timer += Time.deltaTime;
            yield return null;
        }

        pulseIndicator.gameObject.SetActive(false);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float dpsFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(damagePerSecondBase, damagePerSecondAtMax, (float)(fromLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));
        float dpsTo = Mathf.Lerp(damagePerSecondBase, damagePerSecondAtMax, (float)(toLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

        string text = $"Every {CooldownDuration:0.#}s, casts an ice area dealing {DescriptionFormat.ValueRange(fromLevel <= 0 ? 0 : dpsFrom, dpsTo)} Ice damage/s " +
            $"for {zoneDuration:0.#}s and applies {slowStacks} slow stack{(slowStacks == 1 ? "" : "s")} to enemies inside.";

        if (toLevel >= Data.MaxLevel)
            text += "\n\n<b>- Max Level -</b>\nHit enemies receive Ice Vulnerability for 3 seconds.";

        return text;
    }

    public override void OnRemove()
    {
        if (zoneRoutine != null)
            StopCoroutine(zoneRoutine);
        Destroy(pulseIndicator.gameObject);
    }
}
