using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] Transform[] spawnPoints;

    [Header("Budget")]
    [SerializeField] AnimationCurve budgetByCycle = AnimationCurve.Linear(0, 30, 10, 150);
    [SerializeField] CharacterStats fallbackStats = new();

    [Header("Pools")]
    [SerializeField] EnemyDefinitionSO[] enemyPool;
    [SerializeField] WeaponDataSO[] weaponPool;
    [SerializeField] GameObject[] bossPrefabsByCycle;

    [SerializeField] bool debug = false;

    readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();
    readonly HashSet<BallHealth> aliveEnemies = new();

    void Awake()
    {
        foreach (var enemy in enemyPool)
            RegisterPool(enemy.enemyPrefab);
        foreach (var boss in bossPrefabsByCycle)
            RegisterPool(boss);
    }

    void OnEnable() => roundSystem.OnRoundStarted += HandleRoundStarted;
    void OnDisable() => roundSystem.OnRoundStarted -= HandleRoundStarted;

    void RegisterPool(GameObject prefab)
    {
        if (prefab == null || pools.ContainsKey(prefab))
            return;

        pools[prefab] = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(prefab),
            actionOnGet: go => go.SetActive(true),
            actionOnRelease: go => go.SetActive(false),
            actionOnDestroy: go => Destroy(go),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 40);
    }

    void HandleRoundStarted(int round, RoundType type)
    {
        if (type == RoundType.Boss)
            SpawnBoss(round);
        else
            SpawnMobWave(round);
    }

    void SpawnMobWave(int round)
    {
        int cycle = round / 5;
        int totalBudget = CalculateBudget(cycle);
        int remainingBudget = totalBudget;

        if (debug)
            Debug.Log($"[EnemySpawner] Round {round} (cycle {cycle}) — budget: {totalBudget}", this);

        int safetyLimit = 200;
        while (remainingBudget > 0 && safetyLimit-- > 0)
        {
            EnemyDefinitionSO enemyDef = PickAffordable(enemyPool, remainingBudget);
            if (enemyDef == null)
                break;

            WeaponDataSO weapon = PickAffordableWeighted(weaponPool, remainingBudget - enemyDef.Cost);
            int totalCost = enemyDef.Cost + (weapon != null ? weapon.Cost : 0);
            if (totalCost > remainingBudget)
                break;

            SpawnEnemy(enemyDef, weapon);
            remainingBudget -= totalCost;

            if (debug)
                Debug.Log($"[EnemySpawner] Spawned {enemyDef.name} + {(weapon != null ? weapon.weaponName : "no weapon")} (cost {totalCost}) — {remainingBudget}/{totalBudget} remaining", this);
        }

        if (debug)
            Debug.Log($"[EnemySpawner] Round {round} spawn complete — {remainingBudget} budget unspent ({aliveEnemies.Count} enemies alive)", this);
    }

    int CalculateBudget(int cycle) => Mathf.RoundToInt(budgetByCycle.Evaluate(cycle));

    void SpawnBoss(int round)
    {
        int cycleIndex = round / 5 - 1;
        if (bossPrefabsByCycle.Length == 0)
            return;

        GameObject bossPrefab = bossPrefabsByCycle[Mathf.Clamp(cycleIndex, 0, bossPrefabsByCycle.Length - 1)];
        SpawnRawEnemy(bossPrefab);
    }

    T PickAffordable<T>(T[] pool, int budget) where T : ScriptableObject, ICostItem
    {
        List<T> affordable = new();
        foreach (var item in pool)
            if (item.Cost <= budget)
                affordable.Add(item);

        return affordable.Count == 0 ? null : affordable[Random.Range(0, affordable.Count)];
    }

    WeaponDataSO PickAffordableWeighted(WeaponDataSO[] pool, int budget)
    {
        List<WeaponDataSO> affordable = new();
        List<float> weights = new();
        float totalWeight = 0f;

        foreach (var weapon in pool)
        {
            if (weapon.Cost > budget)
                continue;
            float weight = TierUtility.GetTierWeight(weapon.weaponTier);
            affordable.Add(weapon);
            weights.Add(weight);
            totalWeight += weight;
        }

        if (affordable.Count == 0)
            return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;
        for (int i = 0; i < affordable.Count; i++)
        {
            cumulative += weights[i];
            if (roll <= cumulative)
                return affordable[i];
        }

        return affordable[^1];
    }

    void SpawnEnemy(EnemyDefinitionSO enemyDef, WeaponDataSO weapon)
    {
        GameObject instance = GetFromPool(enemyDef.enemyPrefab);
        if (instance == null)
            return;

        if (instance.TryGetComponent(out EnemyLoadout loadout))
        {
            if (weapon != null)
                loadout.Equip(weapon);
            else
                loadout.UnequipToBase(fallbackStats);
        }

        TrackAliveEnemy(instance);
    }

    void SpawnRawEnemy(GameObject prefab)
    {
        GameObject instance = GetFromPool(prefab);
        if (instance != null)
            TrackAliveEnemy(instance);
    }

    GameObject GetFromPool(GameObject prefab)
    {
        if (prefab == null || !pools.TryGetValue(prefab, out var pool))
            return null;

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject instance = pool.Get();
        instance.transform.SetPositionAndRotation(point.position, point.rotation);

        if (instance.TryGetComponent(out BallHealth health))
            health.ResetHealth();

        return instance;
    }

    void TrackAliveEnemy(GameObject instance)
    {
        if (!instance.TryGetComponent(out BallHealth health))
            return;

        aliveEnemies.Add(health);
        GameObject capturedInstance = instance;
        health.OnDeath += hit => HandleEnemyDeath(health, capturedInstance);
    }

    void HandleEnemyDeath(BallHealth health, GameObject instance)
    {
        aliveEnemies.Remove(health);
        pools[GetOriginalPrefabKey(instance)]?.Release(instance);

        if (aliveEnemies.Count == 0 && roundSystem.IsRoundActive)
            roundSystem.EndCurrentRound(RoundOutcome.Cleared);
    }

    GameObject GetOriginalPrefabKey(GameObject instance)
    {
        foreach (var prefab in pools.Keys)
            if (instance.name == prefab.name + "(Clone)")
                return prefab;
        return null;
    }
}
