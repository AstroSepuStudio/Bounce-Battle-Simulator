using System;
using UnityEngine;

public class BallRig : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] BallHealth health;
    [SerializeField] BounceBallComponent bounce;
    [SerializeField] StatusEffectManager statusEffects;
    [SerializeField] StunLock stunLock;
    [SerializeField] WeaponEventHub weaponEvents;
    [SerializeField] PassiveInventory passives;
    [SerializeField] SpellInventory spells;
    [SerializeField] RoundSystem roundSystem;

    [Header("Player")]
    [SerializeField] PlayerLoadout playerLoadout;

    [Header("Enemy")]
    [SerializeField] EnemyLoadout enemyLoadout;
    [SerializeField] PooledEnemyTag pooledEnemyTag;

    public Rigidbody2D RigidBody => rb;
    public BallHealth Health => health;
    public BounceBallComponent Bounce => bounce;
    public StatusEffectManager StatusEffects => statusEffects;
    public StunLock StunLock => stunLock;
    public WeaponEventHub WeaponEvents => weaponEvents;
    public PassiveInventory Passives => passives;
    public SpellInventory Spells => spells;
    public RoundSystem RoundSystem => roundSystem;
    public GameObject Owner => gameObject;
    public PlayerLoadout PlayerLoadout => playerLoadout;
    public EnemyLoadout EnemyLoadout => enemyLoadout;
    public PooledEnemyTag PooledEnemyTag => pooledEnemyTag;

    public Action<HitInfo> OnDamageDealt;

    void Awake()
    {
        if (health == null) health = GetComponent<BallHealth>();
        if (bounce == null) bounce = GetComponent<BounceBallComponent>();
        if (statusEffects == null) statusEffects = GetComponent<StatusEffectManager>();
        if (weaponEvents == null) weaponEvents = GetComponent<WeaponEventHub>();
        if (passives == null) passives = GetComponent<PassiveInventory>();
        if (spells == null) spells = GetComponent<SpellInventory>();
    }

    public void SetRoundSystem(RoundSystem rs)
    {
        roundSystem = rs;
    }
}
