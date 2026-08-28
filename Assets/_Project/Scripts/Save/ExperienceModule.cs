using System;
using UnityEngine;

public class ExperienceModule
{
    readonly SaveData data;
    readonly Action save;

    public event Action<int> OnLevelUp;
    public event Action<int, float, float> OnExperienceChanged;

    public int Level => data.Level;
    public float CurrentXP => data.CurrentXP;

    public ExperienceModule(SaveData data, Action save)
    {
        this.data = data;
        this.save = save;
    }

    public float RequiredXPForLevel(int level) => 1000f * Mathf.Pow(level, 1.5f);

    public void AddExperience(float amount)
    {
        if (amount <= 0f) return;

        data.CurrentXP += amount;

        while (data.CurrentXP >= RequiredXPForLevel(data.Level + 1))
        {
            data.CurrentXP -= RequiredXPForLevel(data.Level + 1);
            data.Level++;
            OnLevelUp?.Invoke(data.Level);
        }

        OnExperienceChanged?.Invoke(data.Level, data.CurrentXP, RequiredXPForLevel(data.Level + 1));
        save();
    }
}
