using System.Collections;
using UnityEngine;

public class CombustionEngineSkill : PassiveSkill
{
    [SerializeField] BurnStatusEffectSO burnSO;
    [SerializeField] float speedPercentPerBurningEnemyPerLevel = 0.02f;
    [SerializeField] int trailUnlockLevel = 10;
    [SerializeField] Transform fireTrailPrefab;
    [SerializeField] float trailSpawnInterval = 0.1f;

    float appliedBonus;
    float speedPercentPerBurningEnemy;
    Coroutine trailRoutine;

    protected override void OnEquip(int level)
    {
        EnemySpawner.Instance.OnAnyEnemyStatusEffectModified += Refresh;

        ApplyBonusForLevel(level);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        ApplyBonusForLevel(newLevel);
    }

    void ApplyBonusForLevel(int level)
    {
        speedPercentPerBurningEnemy = speedPercentPerBurningEnemyPerLevel * level;
        Refresh(burnSO);

        bool shouldHaveTrail = level >= trailUnlockLevel;
        if (shouldHaveTrail && trailRoutine == null)
        {
            trailRoutine = StartCoroutine(TrailRoutine());
        }
        else if (!shouldHaveTrail && trailRoutine != null)
        {
            StopCoroutine(trailRoutine);
            trailRoutine = null;
        }
    }

    void Refresh(StatusEffectSO statusEffect)
    {
        if (statusEffect != null && statusEffect != burnSO) return;

        CharacterStats stats = Context.Health.Stats;

        float newBonus = speedPercentPerBurningEnemy * EnemySpawner.Instance.GetStatusEffectInstances(burnSO);
        stats.CruiseSpeedMultiplier += newBonus - appliedBonus;
        appliedBonus = newBonus;
    }

    IEnumerator TrailRoutine()
    {
        while (true)
        {
            if (fireTrailPrefab != null)
            {
                Transform trailPiece = Instantiate(fireTrailPrefab, Context.Owner.transform.position, Quaternion.identity);
                Destroy(trailPiece.gameObject, 2f); // matches the trail piece's own fade/lifetime
            }

            yield return new WaitForSeconds(trailSpawnInterval);
        }
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        float speedFrom = speedPercentPerBurningEnemyPerLevel * fromLevel * 100f;
        float speedTo = speedPercentPerBurningEnemyPerLevel * toLevel * 100f;

        string text = $"Gain {DescriptionFormat.PercentRange(speedFrom, speedTo)} movement speed per burning enemy.";

        if (toLevel >= trailUnlockLevel)
            text += "\n\n<b>- Max Level -</b>\nLeaves a trail of fire behind you.";

        return text;
    }

    public override void OnRemove()
    {
        EnemySpawner.Instance.OnAnyEnemyStatusEffectModified -= Refresh;

        if (trailRoutine != null)
        {
            StopCoroutine(trailRoutine);
            trailRoutine = null;
        }

        Context.Health.Stats.CruiseSpeedMultiplier -= appliedBonus;
        appliedBonus = 0f;
    }
}
