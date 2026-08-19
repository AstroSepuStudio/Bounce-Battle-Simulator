using System.Collections;
using UnityEngine;

public class HealingWardSkill : SpellSkill
{
    [SerializeField] float baseHealingPS = 0.01f;
    [SerializeField] float maxHealingPS = 0.06f;
    [SerializeField] float zoneDuration = 5f;
    [SerializeField] float baseRadius = 1f;
    [SerializeField] float radiusPercentPerLevel = 0.15f;
    [SerializeField] float pullForce = 4f;
    [SerializeField] Transform zoneIndicator;
    [SerializeField] Transform areaParent;

    [SerializeField] SpriteRenderer areaCircle;
    [SerializeField] ParticleSystem[] particles;
    [SerializeField] AnimationCurve pullForceByDistance = AnimationCurve.EaseInOut(0f, 0.25f, 1f, 1f);

    [SerializeField] float tickInterval = 0.5f;

    Coroutine zoneRoutine;

    float EffectiveHealPercentPerSecond =>
        Mathf.Lerp(baseHealingPS, maxHealingPS, (float)(CurrentLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1));

    float EffectiveRadius => baseRadius * (1f + radiusPercentPerLevel * (CurrentLevel - 1));

    bool PullsPlayer => CurrentLevel >= Data.MaxLevel;

    protected override void OnEquip(int level)
    {
        areaParent.SetParent(null);
        zoneIndicator.SetParent(null);
        zoneIndicator.gameObject.SetActive(false);

        areaCircle.enabled = false;
    }

    protected override void OnShowCastPreview()
    {
        if (zoneIndicator == null)
            return;

        zoneIndicator.gameObject.SetActive(true);
        UpdateIndicator(CastPosition);
    }

    protected override void OnUpdateCastPreview(Vector2 worldPosition)
    {
        UpdateIndicator(worldPosition);
    }

    protected override void OnHideCastPreview()
    {
        if (zoneIndicator != null)
            zoneIndicator.gameObject.SetActive(false);
    }

    void UpdateIndicator(Vector2 worldPosition)
    {
        if (zoneIndicator == null)
            return;

        zoneIndicator.position = worldPosition;
        zoneIndicator.localScale = new Vector3(EffectiveRadius, EffectiveRadius, 1f);
    }

    protected override void OnActivate()
    {
        areaParent.transform.position = CastPosition;
        areaParent.localScale = new Vector3(EffectiveRadius, EffectiveRadius, 1f);

        if (zoneRoutine != null)
            StopCoroutine(zoneRoutine);
        zoneRoutine = StartCoroutine(ZoneRoutine(CastPosition));
    }

    IEnumerator ZoneRoutine(Vector2 center)
    {
        areaCircle.enabled = true;
        foreach (var p in particles)
            p.Play();

        float elapsed = 0f;
        float tickTimer = 0f;
        BallHealth ownerHealth = Context.Health;
        BounceBallComponent ownerBounce = Context.Bounce;

        while (elapsed < zoneDuration)
        {
            float dt = Time.deltaTime;
            elapsed += dt;
            tickTimer += dt;

            float distance = Vector2.Distance(Context.Owner.transform.position, center);
            bool insideRadius = distance <= EffectiveRadius;
            bool heal = tickTimer >= tickInterval;
            if (heal) tickTimer -= tickInterval;

            if (insideRadius)
            {
                if (heal)
                {
                    float healAmount = ownerHealth.Stats.EffectiveMaxHP * EffectiveHealPercentPerSecond * tickInterval;
                    ownerHealth.Heal(healAmount);
                }

                if (PullsPlayer && ownerBounce != null)
                {
                    Vector2 pullDirection = (center - (Vector2)Context.Owner.transform.position).normalized;
                    float normalizedDistance = Mathf.Clamp01(distance / Mathf.Max(EffectiveRadius, 0.0001f));
                    float forceMultiplier = pullForceByDistance.Evaluate(normalizedDistance);

                    ownerBounce.ApplyPullForce(pullDirection, pullForce * forceMultiplier);
                }
            }

            yield return null;
        }

        zoneRoutine = null;
        areaCircle.enabled = false;
        foreach (var p in particles)
            p.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {

    }

    public override void OnRemove()
    {
        if (zoneRoutine != null)
            StopCoroutine(zoneRoutine);
        if (zoneIndicator != null)
            Destroy(zoneIndicator.gameObject);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        if (Data == null)
        {
            Debug.LogWarning("[HealingWard] No data has been set");
            return "No valid data of the spell found";
        }

        float healFromPercent = fromLevel <= 0 ? 0 : Mathf.Lerp(baseHealingPS, maxHealingPS, (float)(fromLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1)) * 100f;
        float healToPercent = Mathf.Lerp(baseHealingPS, maxHealingPS, (float)(toLevel - 1) / Mathf.Max(1, Data.MaxLevel - 1)) * 100f;

        string text = $"Creates a healing zone restoring {DescriptionFormat.PercentRange(healFromPercent, healToPercent)} max HP/s for {zoneDuration:0.#}s.";

        if (toLevel >= Data.MaxLevel)
            text += "\n\n<b>- Max Level -</b>\nPulls you toward the center of the effect.";

        return text;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(CastPosition, EffectiveRadius);
    }
}
