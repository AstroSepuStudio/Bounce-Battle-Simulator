using System;
using UnityEngine;

public class PooledEnemyTag : MonoBehaviour
{
    public GameObject SourcePrefab { get; private set; }
    public event Action<PooledEnemyTag> OnPooledDeath;

    [SerializeField] BallRig ball;

    public BallRig Ball => ball;

    void Awake()
    {
        if (ball == null)
            ball = GetComponent<BallRig>();

        ball.Health.OnDeath += HandleDeath;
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
