using UnityEngine;

public abstract class StatusEffectSO : ScriptableObject
{
    [Header("Info")]
    public string EffectName = "Status Effect";
    [TextArea(5, 10)] public string Description = "";
    public Sprite Icon;
    public Color IconColor = Color.white;
    public StatusEffectCategory Category = StatusEffectCategory.Debuff;

    public GameObject VisualEffectPrefab;

    [Header("Stacking")]
    public bool Stackable = false;
    public int MaxStacks = 1;
    public bool RefreshDurationOnApply = true;

    [Header("Timing")]
    public float Duration = 5f;
    public int TicksPerSecond = 1;

    public float TickDeltaTime => TicksPerSecond > 0 ? 1f / TicksPerSecond : 0f;

    public virtual void OnApplied(StatusEffectManager manager, ActiveStatusEffect instance) { }
    public virtual void OnStackAdded(StatusEffectManager manager, ActiveStatusEffect instance) { }
    public virtual void OnMaxStacksReached(StatusEffectManager manager, ActiveStatusEffect instance) { }

    public virtual void OnTick(StatusEffectManager manager, ActiveStatusEffect instance) { }

    public virtual void OnStackRemoved(StatusEffectManager manager, ActiveStatusEffect instance) { }
    public virtual void OnExpired(StatusEffectManager manager, ActiveStatusEffect instance) { }
    public virtual void OnRemoved(StatusEffectManager manager, ActiveStatusEffect instance) { }
}
