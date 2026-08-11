using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(StatusEffectManager))]
public class StatusEffectVisualController : MonoBehaviour
{
    [SerializeField] StatusEffectManager statusEffects;

    [Header("Icons")]
    [SerializeField] StatusEffectIconUI iconPrefab;
    [SerializeField] Transform iconContainer;

    [Header("Particles")]
    [SerializeField] Transform particleAnchor;

    readonly Dictionary<StatusEffectSO, StatusEffectIconUI> activeIcons = new();
    readonly Dictionary<StatusEffectSO, ParticleSystem> particlePool = new();

    void Awake()
    {
        if (statusEffects == null)
            statusEffects = GetComponent<StatusEffectManager>();

        if (particleAnchor == null)
            particleAnchor = transform;
    }

    void OnEnable()
    {
        statusEffects.OnEffectApplied += HandleEffectApplied;
        statusEffects.OnStackAdded += HandleStackChanged;
        statusEffects.OnStackRemoved += HandleStackChanged;
        statusEffects.OnEffectRemoved += HandleEffectRemoved;
    }

    void OnDisable()
    {
        statusEffects.OnEffectApplied -= HandleEffectApplied;
        statusEffects.OnStackAdded -= HandleStackChanged;
        statusEffects.OnStackRemoved -= HandleStackChanged;
        statusEffects.OnEffectRemoved -= HandleEffectRemoved;
    }

    void HandleEffectApplied(ActiveStatusEffect instance)
    {
        SpawnIcon(instance);
        PlayParticles(instance.Data);
    }

    void HandleStackChanged(ActiveStatusEffect instance)
    {
        if (activeIcons.TryGetValue(instance.Data, out var icon))
            icon.SetStacks(instance.Stacks);
    }

    void HandleEffectRemoved(StatusEffectSO data)
    {
        if (activeIcons.TryGetValue(data, out var icon))
        {
            if (icon != null)
                Destroy(icon.gameObject);
            activeIcons.Remove(data);
        }

        StopParticles(data);
    }

    void SpawnIcon(ActiveStatusEffect instance)
    {
        if (iconPrefab == null || iconContainer == null) return;
        if (activeIcons.ContainsKey(instance.Data)) return;

        var icon = Instantiate(iconPrefab, iconContainer);
        icon.Initialize(instance.Data);
        icon.SetStacks(instance.Stacks);
        activeIcons[instance.Data] = icon;
    }

    void PlayParticles(StatusEffectSO data)
    {
        if (data.VisualEffectPrefab == null) return;

        if (particlePool.TryGetValue(data, out var pooled))
        {
            if (pooled != null)
                pooled.Play();
            return;
        }

        var instance = Instantiate(data.VisualEffectPrefab, particleAnchor.position, Quaternion.identity, particleAnchor);
        if (instance.TryGetComponent(out ParticleSystem ps))
        {
            ps.Play();
            particlePool[data] = ps;
        }
    }

    void StopParticles(StatusEffectSO data)
    {
        if (!particlePool.TryGetValue(data, out var pooled) || pooled == null)
            return;

        pooled.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}
