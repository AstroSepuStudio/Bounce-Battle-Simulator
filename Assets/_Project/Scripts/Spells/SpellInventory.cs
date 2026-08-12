using System;
using System.Collections.Generic;
using UnityEngine;

public class SpellInventory : MonoBehaviour
{
    [SerializeField] BallRig ball;
    [SerializeField] Transform spellParent;
    [SerializeField] int maxSlots = 4;

    readonly List<SpellSkill> equipped = new();

    public IReadOnlyList<SpellSkill> Equipped => equipped;
    public bool HasFreeSlot => equipped.Count < maxSlots;

    public event Action OnEquippedChanged;

    public bool IsEquipped(SpellDataSO data) => FindEquipped(data) != null;

    public int GetLevel(SpellDataSO data)
    {
        SpellSkill existing = FindEquipped(data);
        return existing != null ? existing.CurrentLevel : 0;
    }

    public bool EquipNew(SpellDataSO data)
    {
        if (data == null || data.SpellPrefab == null || !HasFreeSlot || IsEquipped(data))
            return false;

        SpellSkill instance = Instantiate(data.SpellPrefab, spellParent);
        instance.Initialize(ball, data, 1);
        equipped.Add(instance);
        OnEquippedChanged?.Invoke();
        return true;
    }

    public bool LevelUp(SpellDataSO data, int level)
    {
        SpellSkill existing = FindEquipped(data);
        if (existing == null || level <= existing.CurrentLevel || level > data.MaxLevel)
            return false;

        existing.ApplyLevel(level);
        OnEquippedChanged?.Invoke();
        return true;
    }

    SpellSkill FindEquipped(SpellDataSO data)
    {
        foreach (var entry in equipped)
            if (entry != null && entry.Data == data)
                return entry;
        return null;
    }
}
