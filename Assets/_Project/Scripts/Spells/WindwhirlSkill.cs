using System.Collections;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class WindwhirlSkill : SpellSkill
{
    [SerializeField] int bossPullLevel = 10;
    [SerializeField] float baseRadius = 4f;
    [SerializeField] float radiusPercentPerLevel = 0.05f;
    [SerializeField] float pullForce = 6f;
    [SerializeField] float pullDuration = 1.5f;
    [SerializeField] LayerMask targetLayers;
    [SerializeField] Transform castIndicator;
    [SerializeField] ParticleSystem particles;

    Coroutine pullRoutine;

    float EffectiveRadius => baseRadius * (1f + radiusPercentPerLevel * (CurrentLevel - 1));
    bool CanPullBosses => CurrentLevel >= Data.MaxLevel;

    protected override void OnEquip(int level)
    {
        if (castIndicator != null)
        {
            castIndicator.SetParent(null, worldPositionStays: true);
            castIndicator.gameObject.SetActive(false);
        }
        if (particles != null)
            particles.transform.SetParent(null);
    }

    protected override void OnShowCastPreview()
    {
        if (castIndicator == null)
            return;

        castIndicator.gameObject.SetActive(true);
        UpdateIndicator(CastPosition);
    }

    protected override void OnUpdateCastPreview(Vector2 worldPosition)
    {
        UpdateIndicator(worldPosition);
    }

    protected override void OnHideCastPreview()
    {
        if (castIndicator != null)
            castIndicator.gameObject.SetActive(false);
    }

    void UpdateIndicator(Vector2 worldPosition)
    {
        if (castIndicator == null)
            return;

        float diameter = EffectiveRadius * 2f;
        castIndicator.position = worldPosition;
        castIndicator.localScale = new Vector3(diameter, diameter, 1f);
    }

    public override void OnRemove()
    {
        if (pullRoutine != null)
            StopCoroutine(pullRoutine);

        if (castIndicator != null)
            Destroy(castIndicator.gameObject);
    }

    protected override void OnActivate()
    {
        particles.transform.position = castIndicator.position;
        particles.transform.localScale = new Vector3(EffectiveRadius, EffectiveRadius, EffectiveRadius);
        particles.Play();

        if (pullRoutine != null)
            StopCoroutine(pullRoutine);
        pullRoutine = StartCoroutine(PullRoutine(CastPosition, EffectiveRadius));
    }

    IEnumerator PullRoutine(Vector2 center, float radius)
    {
        float elapsed = 0f;

        while (elapsed < pullDuration)
        {
            elapsed += Time.deltaTime;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, radius, targetLayers);
            foreach (var hit in hits)
            {
                if (hit.gameObject == Context.Owner || hit.transform.IsChildOf(Context.Owner.transform))
                    continue;
                if (hit.CompareTag(Context.Owner.tag))
                    continue;

                BallHealth targetHealth = hit.GetComponentInParent<BallHealth>();
                if (!CanPullBosses && targetHealth != null && targetHealth.IsBoss)
                    continue;

                if (!hit.TryGetComponent(out BounceBallComponent bounce))
                    continue;

                Vector2 pullDirection = (center - (Vector2)hit.transform.position).normalized;
                bounce.ApplyPullForce(pullDirection, pullForce);
            }

            yield return null;
        }

        pullRoutine = null;
        particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    protected override float GetCooldownForLevel(int level) => Data.BaseCooldown;

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float radiusFrom = baseRadius * (1f + radiusPercentPerLevel * Mathf.Max(0, fromLevel - 1));
        float radiusTo = baseRadius * (1f + radiusPercentPerLevel * (toLevel - 1));
        string text = $"Pulls nearby enemies inward for {pullDuration} seconds." +
            $"\nRadius: {DescriptionFormat.ValueRange(fromLevel <= 0 ? 0 : radiusFrom, radiusTo, "m")}";

        if (toLevel >= bossPullLevel)
            text += "\n\n<b>- Max Level -</b>\nCan now pull Bosses.";

        return text;
    }
}
