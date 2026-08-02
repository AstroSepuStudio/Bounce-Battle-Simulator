using System;
using UnityEngine;

public class PooledEnemyTag : MonoBehaviour
{
    public GameObject SourcePrefab { get; private set; }
    public event Action<PooledEnemyTag> OnPooledDeath;

    BallHealth health;

    void Awake()
    {
        health = GetComponent<BallHealth>();
        health.OnDeath += HandleDeath;
    }

    public void SetSourcePrefab(GameObject prefab)
    {
        SourcePrefab = prefab;
    }

    void HandleDeath(HitInfo hit)
    {
        OnPooledDeath?.Invoke(this);
    }
}
