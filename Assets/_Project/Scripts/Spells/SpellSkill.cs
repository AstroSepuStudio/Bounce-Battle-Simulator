using UnityEngine;

public abstract class SpellSkill : MonoBehaviour
{
    public SpellDataSO Data;
    protected UpgradeContext Context { get; private set; }
    public int CurrentLevel { get; private set; }
    protected Vector2 CastPosition { get; private set; }

    float cooldownRemaining;
    float EffectiveCooldownReduction => Context?.Health != null ? Context.Health.Stats.CooldownReductionPercent : 0f;

    public bool IsReady => cooldownRemaining <= 0f;
    public float CooldownDuration => GetCooldownForLevel(CurrentLevel) * (1f - EffectiveCooldownReduction);
    public float CooldownRemaining => cooldownRemaining;

    public void Initialize(UpgradeContext context, SpellDataSO data, int level)
    {
        Context = context;
        Data = data;
        CurrentLevel = level;
        cooldownRemaining = 0f;
        CastPosition = Context.Owner.transform.position;
        OnEquip(level);
    }

    public void ApplyLevel(int newLevel)
    {
        int previousLevel = CurrentLevel;
        CurrentLevel = newLevel;
        OnLevelUp(previousLevel, newLevel);
    }

    void Update()
    {
        if (cooldownRemaining > 0f)
            cooldownRemaining -= Time.deltaTime;
    }

    public void TryActivate(Vector2 castPosition)
    {
        if (!IsReady)
            return;

        CastPosition = castPosition;
        OnActivate();
        cooldownRemaining = CooldownDuration;
    }

    public void OnThresholdChanged(bool isPastThreshold, Vector2 worldPosition)
    {
        CastPosition = worldPosition;
        if (isPastThreshold)
            OnShowCastPreview();
        else
            OnHideCastPreview();
    }

    public void OnThresholdHeld(Vector2 worldPosition)
    {
        CastPosition = worldPosition;
        OnUpdateCastPreview(worldPosition);
    }

    protected virtual float GetCooldownForLevel(int level) => Data != null ? Data.BaseCooldown : 20f;

    public abstract string BuildDescription(int fromLevel, int toLevel);
    protected abstract void OnActivate();
    protected virtual void OnShowCastPreview() { }
    protected virtual void OnUpdateCastPreview(Vector2 worldPosition) { }
    protected virtual void OnHideCastPreview() { }
    protected virtual void OnEquip(int level) { }
    protected virtual void OnLevelUp(int previousLevel, int newLevel) { }
    public virtual void OnRemove() { }
}
