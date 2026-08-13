using System.Collections;
using UnityEngine;

public class CombustionEngineSkill : PassiveSkill
{
    [SerializeField] FireTrailManager trailManager;
    [SerializeField] BurnStatusEffectSO burnSO;
    [SerializeField] float speedPercentPerBurningEnemyPerLevel = 0.02f;
    [SerializeField] int trailUnlockLevel = 10;

    [Header("Fire Trail")]
    [SerializeField] float trailSpawnInterval = 0.1f;
    [SerializeField] float trailRadius = 0.75f;
    [SerializeField] float trailDamagePerSecond = 2f;
    [SerializeField] float trailTickInterval = 0.25f;
    [SerializeField] float trailPieceLifetime = 2f;

    float appliedBonus;
    float speedPercentPerBurningEnemy;
    Coroutine trailRoutine;
    WaitForSeconds trailDelay;

    protected override void OnEquip(int level)
    {
        EnemySpawner.Instance.OnAnyEnemyStatusEffectModified -= Refresh;
        EnemySpawner.Instance.OnAnyEnemyStatusEffectModified += Refresh;

        ApplyBonusForLevel(level);
        trailDelay = new WaitForSeconds(trailSpawnInterval);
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

        int q = EnemySpawner.Instance.GetStatusEffectInstances(burnSO);
        float newBonus = speedPercentPerBurningEnemy * q;
        stats.CruiseSpeedMultiplier += newBonus - appliedBonus;
        appliedBonus = newBonus;
    }

    IEnumerator TrailRoutine()
    {
        while (true)
        {
            trailManager.SpawnTrailPiece(
                Context.Owner.transform.position + Vector3.forward,
                trailRadius,
                trailDamagePerSecond,
                trailTickInterval,
                trailPieceLifetime,
                Context);

            yield return trailDelay;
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
