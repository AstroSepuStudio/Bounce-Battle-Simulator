using System.Collections.Generic;
using UnityEngine;

public class PassiveInventory : MonoBehaviour
{
    [SerializeField] Transform passParent;
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] int maxSlots = 4;
    BallHealth health;
    readonly List<PassiveSkill> equipped = new();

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
        if (data == null || data.passivePrefab == null)
            return false;

        PassiveSkill existing = FindEquipped(data);
        if (existing != null)
        {
            if (existing.CurrentLevel >= data.maxLevel)
                return false;
            existing.ApplyLevel(existing.CurrentLevel + 1);
            return true;
        }

        if (!HasFreeSlot)
            return false;

        var context = new PassiveContext { Owner = gameObject, Health = health, RoundSystem = roundSystem };
        PassiveSkill instance = Instantiate(data.passivePrefab, passParent);
        instance.Initialize(context, data, 1);
        equipped.Add(instance);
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
    }

    PassiveSkill FindEquipped(PassiveDataSO data)
    {
        foreach (var entry in equipped)
            if (entry != null && entry.Data == data)
                return entry;
        return null;
    }
}
