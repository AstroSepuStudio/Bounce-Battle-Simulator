using System;
using System.Collections.Generic;
using UnityEngine;

public class PassiveInventory : MonoBehaviour
{
    [SerializeField] Transform passParent;
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] BounceBallComponent ballComponent;
    [SerializeField] int maxSlots = 4;
    BallHealth health;
    
    readonly List<PassiveSkill> equipped = new();

    public event Action OnEquippedChanged;

    public IReadOnlyList<PassiveSkill> Equipped => equipped;
    public bool HasFreeSlot => equipped.Count < maxSlots;

    void Awake() => health = GetComponent<BallHealth>();

    public void Initialize(RoundSystem roundSystem)
    {
        this.roundSystem = roundSystem;
    }

    public int GetLevel(PassiveDataSO data)
    {
        PassiveSkill existing = FindEquipped(data);
        return existing != null ? existing.CurrentLevel : 0;
    }

    public bool TryEquip(PassiveDataSO data)
    {
        if (data == null || data.PassivePrefab == null)
            return false;

        PassiveSkill existing = FindEquipped(data);
        if (existing != null)
        {
            if (existing.CurrentLevel >= data.MaxLevel)
                return false;
            existing.ApplyLevel(existing.CurrentLevel + 1);
            return true;
        }

        if (!HasFreeSlot)
            return false;

        var context = new UpgradeContext { Owner = gameObject, Health = health, RoundSystem = roundSystem, OwnerBall = ballComponent };
        PassiveSkill instance = Instantiate(data.PassivePrefab, passParent);
        instance.Initialize(context, data, 1);
        equipped.Add(instance);
        OnEquippedChanged?.Invoke();

        return true;
    }

    public bool EquipAtLevel(PassiveDataSO data, int level)
    {
        if (data == null || data.PassivePrefab == null)
        {
            Debug.LogWarning($"[PassiveInventory] {gameObject.name} EquipAtLevel called with null data or missing passivePrefab.", this);
            return false;
        }

        PassiveSkill existing = FindEquipped(data);
        if (existing != null)
        {
            if (level <= existing.CurrentLevel || level > data.MaxLevel)
            {
                Debug.LogWarning($"[PassiveInventory] {gameObject.name} rejected level {level} for {data.PassiveName} (current {existing.CurrentLevel}, max {data.MaxLevel}).", this);
                return false;
            }

            existing.ApplyLevel(level);
            Debug.Log($"[PassiveInventory] {gameObject.name} leveled {data.PassiveName} to Lv.{level}", this);
            OnEquippedChanged?.Invoke();
            return true;
        }

        if (!HasFreeSlot)
        {
            Debug.LogWarning($"[PassiveInventory] {gameObject.name} has no free slot for {data.PassiveName} ({equipped.Count}/{maxSlots}).", this);
            return false;
        }

        var context = new UpgradeContext { Owner = gameObject, Health = health, RoundSystem = roundSystem, OwnerBall = ballComponent };
        PassiveSkill instance = Instantiate(data.PassivePrefab, passParent);
        instance.Initialize(context, data, level);
        equipped.Add(instance);

        Debug.Log($"[PassiveInventory] {gameObject.name} equipped {data.PassiveName} at Lv.{level} ({equipped.Count}/{maxSlots}), RoundSystem={(roundSystem != null ? "OK" : "NULL")}", this);
        OnEquippedChanged?.Invoke();
        return true;
    }

    public void Unequip(PassiveDataSO data)
    {
        PassiveSkill existing = FindEquipped(data);
        if (existing == null)
            return;

        existing.OnRemove();
        equipped.Remove(existing);
        Destroy(existing.gameObject);
        OnEquippedChanged?.Invoke();
    }

    public void UnequipAll()
    {
        foreach (var entry in equipped)
        {
            if (entry == null) continue;
            entry.OnRemove();
            Destroy(entry.gameObject);
        }
        equipped.Clear();
        OnEquippedChanged?.Invoke();
    }

    PassiveSkill FindEquipped(PassiveDataSO data)
    {
        foreach (var entry in equipped)
            if (entry != null && entry.Data == data)
                return entry;
        return null;
    }
}
