using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class FireTrailManager : MonoBehaviour
{
    [SerializeField] StatusEffectSO burnSO;
    [SerializeField] FireTrailPiece piecePrefab;
    [SerializeField] float particleLifetime = 1f;
    [SerializeField] int defaultCapacity = 20;
    [SerializeField] int maxSize = 80;

    ObjectPool<FireTrailPiece> pool;

    class ActiveTrail
    {
        public FireTrailPiece Piece;
        public Vector2 Position;
        public float SqrRadius;
        public float DamagePerTick;
        public float TickInterval;
        public float TickTimer;
        public float RemainingLifetime;
        public float FadeStartTime;
        public bool HasStartedFade;
        public BallRig Owner;
    }

    readonly List<ActiveTrail> activeTrails = new();
    readonly List<BallRig> enemySnapshot = new();
    readonly HashSet<BallRig> hitThisFrame = new();

    void Awake()
    {
        pool = new ObjectPool<FireTrailPiece>(
            createFunc: () => Instantiate(piecePrefab, Vector3.zero, Quaternion.identity),
            actionOnGet: p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Destroy(p.gameObject),
            collectionCheck: false,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize);
    }

    public void SpawnTrailPiece(Vector3 position, float radius, float damagePerSecond, float tickInterval, float lifetime, BallRig owner)
    {
        FireTrailPiece piece = pool.Get();
        piece.Activate(position);

        activeTrails.Add(new ActiveTrail
        {
            Piece = piece,
            Position = position,
            SqrRadius = radius * radius,
            DamagePerTick = damagePerSecond * tickInterval,
            TickInterval = tickInterval,
            TickTimer = tickInterval,
            RemainingLifetime = lifetime,
            FadeStartTime = Mathf.Max(0f, lifetime - particleLifetime),
            HasStartedFade = false,
            Owner = owner
        });
    }

    void Update()
    {
        if (activeTrails.Count == 0) return;

        float dt = Time.deltaTime;
        bool needsSnapshot = true;

        for (int i = activeTrails.Count - 1; i >= 0; i--)
        {
            var trail = activeTrails[i];

            if (trail.Piece == null)
            {
                activeTrails.RemoveAt(i);
                continue;
            }

            trail.TickTimer -= dt;
            if (trail.TickTimer <= 0f)
            {
                trail.TickTimer += trail.TickInterval;

                if (needsSnapshot)
                {
                    RefreshEnemySnapshot();
                    needsSnapshot = false;
                }

                ApplyDamageInRadius(trail);
            }

            trail.RemainingLifetime -= dt;

            if (!trail.HasStartedFade && trail.RemainingLifetime <= particleLifetime)
            {
                trail.HasStartedFade = true;
                trail.Piece.Deactivate();
            }

            if (trail.RemainingLifetime <= 0f)
            {
                pool.Release(trail.Piece);
                activeTrails.RemoveAt(i);
            }
        }

        if (!needsSnapshot)
            hitThisFrame.Clear();
    }

    void RefreshEnemySnapshot()
    {
        enemySnapshot.Clear();
        enemySnapshot.AddRange(EnemySpawner.Instance.aliveEnemies);
    }

    void ApplyDamageInRadius(ActiveTrail trail)
    {
        foreach (var enemy in enemySnapshot)
        {
            if (enemy == null || enemy.Health.IsDead)
                continue;

            if (hitThisFrame.Contains(enemy))
                continue;

            Vector2 enemyPosition = enemy.transform.position;
            if ((enemyPosition - trail.Position).sqrMagnitude > trail.SqrRadius)
                continue;

            hitThisFrame.Add(enemy);

            var hitInfo = new HitInfo(trail.Owner, enemy, trail.DamagePerTick, Vector2.zero, HitSourceType.DOT, DamageElement.Fire, "FireTrail");
            enemy.Health.ApplyDamage(hitInfo);
            enemy.StatusEffects.ApplyEffect(burnSO, trail.Owner);
        }
    }
}
