using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] Transform[] spawnPoints;

    [Header("Budget (count)")]
    [SerializeField] AnimationCurve budgetByCycle = AnimationCurve.Linear(0, 30, 10, 150);
    [SerializeField] AnimationCurve passiveBudgetPerEnemyByCycle = AnimationCurve.Linear(0, 0, 10, 15);
    [SerializeField] CharacterStats fallbackStats = new();

    [Header("Scaling (toughness)")]
    [SerializeField] AnimationCurve hpMultiplierByCycle = AnimationCurve.Linear(0, 1f, 50, 3f);
    [SerializeField] AnimationCurve weaponLevelByCycle = AnimationCurve.Linear(0, 1, 50, 6);
    [SerializeField] AnimationCurve passiveLevelByCycle = AnimationCurve.Linear(0, 1, 50, 4);

    [Header("Pools")]
    [SerializeField] EnemyDefinitionSO[] enemyPool;
    [SerializeField] WeaponDataSO[] weaponPool;
    [SerializeField] GameObject[] bossPrefabsByCycle;
    [SerializeField] PassiveDataSO[] passivePool;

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
        int cycle = round / roundSystem.BossInterval;
        int totalBudget = CalculateBudget(round);
        int remainingBudget = totalBudget;
        int passiveBudgetPerEnemy = Mathf.RoundToInt(passiveBudgetPerEnemyByCycle.Evaluate(round));

        float hpMultiplier = hpMultiplierByCycle.Evaluate(round);
        int weaponLevel = Mathf.RoundToInt(weaponLevelByCycle.Evaluate(round));
        int passiveLevel = Mathf.RoundToInt(passiveLevelByCycle.Evaluate(round));

        if (debug)
            Debug.Log($"[EnemySpawner] === Round {round}, cycle {cycle} === budget={totalBudget}, " +
                $"HP x{hpMultiplier:0.00}, weaponLv={weaponLevel}, passiveLv={passiveLevel}", this);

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

            SpawnEnemy(enemyDef, weapon, passiveBudgetPerEnemy, hpMultiplier, weaponLevel, passiveLevel);
            remainingBudget -= totalCost;

            if (debug)
                Debug.Log($"[EnemySpawner] Spawned {enemyDef.name} + {(weapon != null ? weapon.WeaponName : "no weapon")} " +
                    $"(cost {totalCost}) — {remainingBudget}/{totalBudget} remaining", this);
        }

        if (debug)
            Debug.Log($"[EnemySpawner] Round {round} spawn complete — {remainingBudget} budget unspent ({aliveEnemies.Count} enemies alive)", this);
    }

    int CalculateBudget(int cycle) => Mathf.RoundToInt(budgetByCycle.Evaluate(cycle));

    void SpawnBoss(int round)
    {
        int cycle = round / roundSystem.BossInterval;

        float hpMultiplier = hpMultiplierByCycle.Evaluate(cycle);
        int weaponLevel = Mathf.RoundToInt(weaponLevelByCycle.Evaluate(cycle));

        int cycleIndex = round / 5 - 1;
        if (bossPrefabsByCycle.Length == 0)
            return;

        GameObject bossPrefab = bossPrefabsByCycle[Mathf.Clamp(cycleIndex, 0, bossPrefabsByCycle.Length - 1)];
        SpawnBoss(bossPrefab, hpMultiplier, weaponLevel);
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
            float weight = TierUtility.GetTierWeight(weapon.WeaponTier);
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

    void SpawnEnemy(EnemyDefinitionSO enemyDef, WeaponDataSO weapon, int passiveBudget, float hpMultiplier, int weaponLevel, int passiveLevel)
    {
        GameObject instance = GetFromPool(enemyDef.enemyPrefab);
        if (instance == null)
        {
            Debug.LogWarning($"[EnemySpawner] GetFromPool returned null for {enemyDef.name}.", this);
            return;
        }

        if (instance.TryGetComponent(out EnemyLoadout loadout))
        {
            if (weapon != null)
                loadout.Equip(weapon, Mathf.Clamp(weaponLevel, 1, weapon.MaxLevel), hpMultiplier);
            else
                loadout.UnequipToBase(fallbackStats, hpMultiplier);
        }
        else
        {
            Debug.LogWarning($"[EnemySpawner] {enemyDef.enemyPrefab.name} has no EnemyLoadout component — weapon/HP scaling skipped.", this);
        }

        if (instance.TryGetComponent(out PassiveInventory passives))
        {
            passives.Initialize(roundSystem);
            passives.UnequipAll();

            int remaining = passiveBudget;
            int passiveSafetyLimit = 20;
            int equippedCount = 0;
            while (remaining > 0 && passiveSafetyLimit-- > 0)
            {
                PassiveDataSO picked = PickAffordable(passivePool, remaining);
                if (picked == null)
                    break;

                int targetLevel = Mathf.Clamp(passiveLevel, 1, picked.MaxLevel);
                if (!passives.EquipAtLevel(picked, targetLevel))
                    break;

                equippedCount++;
                remaining -= picked.Cost;
            }

            if (debug)
                Debug.Log($"[EnemySpawner] {enemyDef.name}: equipped {equippedCount} passives from budget {passiveBudget} (target Lv.{passiveLevel})", this);
        }
        else
        {
            Debug.LogWarning($"[EnemySpawner] {enemyDef.enemyPrefab.name} has no PassiveInventory component — passives skipped.", this);
        }

        TrackAliveEnemy(instance);
    }

    void SpawnBoss(GameObject prefab, float hpMultiplier, int weaponLevel)
    {
        GameObject instance = GetFromPool(prefab);
        if (instance != null)
            TrackAliveEnemy(instance);

        if (instance.TryGetComponent(out EnemyLoadout loadout))
            loadout.InitializeBoss(weaponLevel, hpMultiplier);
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

        if (instance.TryGetComponent(out PooledEnemyTag tag))
            tag.SetSourcePrefab(prefab);

        return instance;
    }

    void TrackAliveEnemy(GameObject instance)
    {
        if (!instance.TryGetComponent(out BallHealth health))
            return;

        aliveEnemies.Add(health);

        if (instance.TryGetComponent(out PooledEnemyTag tag))
        {
            tag.OnPooledDeath -= HandlePooledDeath;
            tag.OnPooledDeath += HandlePooledDeath;
        }
    }

    void HandlePooledDeath(PooledEnemyTag tag)
    {
        aliveEnemies.Remove(tag.GetComponent<BallHealth>());

        if (tag.SourcePrefab != null && pools.TryGetValue(tag.SourcePrefab, out var pool))
            pool.Release(tag.gameObject);

        if (aliveEnemies.Count == 0 && roundSystem.IsRoundActive)
            roundSystem.EndCurrentRound(RoundOutcome.Cleared);
    }
}
