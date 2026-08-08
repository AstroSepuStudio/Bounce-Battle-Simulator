using UnityEngine;

public abstract class PassiveSkill : MonoBehaviour
{
    protected UpgradeContext Context { get; private set; }
    public PassiveDataSO Data { get; private set; }
    public int CurrentLevel { get; private set; }

    public void Initialize(UpgradeContext context, PassiveDataSO data, int level)
    {
        Context = context;
        Data = data;
        CurrentLevel = level;
        OnEquip(level);
    }

    public void ApplyLevel(int newLevel)
    {
        int previousLevel = CurrentLevel;
        CurrentLevel = newLevel;
        OnLevelUp(previousLevel, newLevel);
    }

    public abstract string BuildDescription(int fromLevel, int toLevel);

    protected abstract void OnEquip(int level);
    protected abstract void OnLevelUp(int previousLevel, int newLevel);
    public abstract void OnRemove();
}
