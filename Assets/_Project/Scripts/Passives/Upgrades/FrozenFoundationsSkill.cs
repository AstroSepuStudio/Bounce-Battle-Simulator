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

    [SerializeField] SlownessStatusEffectSO slownessSO;
    [SerializeField] IceVulnerabilityStatusEffectSO iceVulnerabilitySO;

    [SerializeField] Transform pulseIndicator;

    float cooldownTimer;
    Coroutine zoneRoutine;

    bool AppliesVulnerability => CurrentLevel >= Data.MaxLevel || CurrentLevel >= vulnLvlUnlock;

    float EffectiveDamagePerSecond =>
        Mathf.Lerp(damagePerSecondBase, damagePerSecondAtMax, (float)(CurrentLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

    protected override void OnEquip(int level)
    {
        pulseIndicator.SetParent(null);
        pulseIndicator.gameObject.SetActive(false);
        cooldownTimer = cooldown;
    }

    protected override void OnLevelUp(int previousLevel, int newLevel) { }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            cooldownTimer += cooldown;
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

        if (pulseIndicator != null)
            pulseIndicator.gameObject.SetActive(false);

        zoneRoutine = null;
    }

    void ShowIndicator(Vector2 center)
    {
        pulseIndicator.gameObject.SetActive(true);
        pulseIndicator.position = center;
        pulseIndicator.localScale = new Vector3(radius, radius, 1f);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float dpsFrom = fromLevel <= 0 ? 0 : Mathf.Lerp(damagePerSecondBase, damagePerSecondAtMax, (float)(fromLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));
        float dpsTo = Mathf.Lerp(damagePerSecondBase, damagePerSecondAtMax, (float)(toLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

        string text = $"Every {cooldown:0.#}s, casts an ice area dealing {DescriptionFormat.ValueRange(dpsFrom, dpsTo)} Ice damage/s " +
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
