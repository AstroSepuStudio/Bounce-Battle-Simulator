using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeSelectionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Canvas upgradeCanvas;
    [SerializeField] GameObject upgradePanel;
    [SerializeField] UpgradeSlot[] upgradeSlots;
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] BallHealth playerHealth;
    [SerializeField] Sprite spellIcon, swapIcon, sacrificeIcon, upgradeIcon;

    [Header("Passive")]
    [SerializeField] PassiveInventory passInventory;
    [SerializeField] PassiveDB passiveDB;

    [Header("Stat Up")]
    [SerializeField] StatUpDB statUpDB;
    [SerializeField] float statUpChance = 0.05f;

    [Header("Spell")]
    [SerializeField] SpellInventory spellInventory;
    [SerializeField] SpellDB spellDB;

    [Header("Sacrifice Results")]
    [SerializeField] SacrificeResultsPanel sacrificeResultsPanel;

    [Header("Config")]
    [SerializeField] float nextRoundDelay = 2f;
    [SerializeField] int passiveDraftQuantity = 3;
    [SerializeField] float ownedOptionWeightMultiplier = 3f;

    IDraftOption[] currentDraft;
    IWeapon equippedWeapon;
    WeaponDataSO equippedWeaponData;

    readonly struct LevelUpTarget
    {
        public readonly Action Apply;
        public readonly Sprite Icon;
        public readonly string Name;
        public readonly string Description;
        public readonly Tier Tier;
        public readonly int FromLevel;

        public LevelUpTarget(Action apply, Sprite icon, string name, string description, Tier tier, int fromLevel)
        {
            Apply = apply;
            Icon = icon;
            Name = name;
            Description = description;
            Tier = tier;
            FromLevel = fromLevel;
        }
    }

    void OnEnable() => roundSystem.OnRoundEnded += HandleRoundEnded;
    void OnDisable() => roundSystem.OnRoundEnded -= HandleRoundEnded;

    void Start()
    {
        currentDraft = new IDraftOption[upgradeSlots.Length];

        foreach (var slot in upgradeSlots)
            slot.SetUp(this);

        roundSystem.StartNextRound();
        upgradeCanvas.enabled = false;
    }

    public void SetWeapon(IWeapon weapon, WeaponDataSO weaponData)
    {
        equippedWeapon = weapon;
        equippedWeaponData = weaponData;
    }

    void HandleRoundEnded(int round, RoundType type, RoundOutcome outcome)
    {
        if (outcome != RoundOutcome.Cleared)
        {
            Debug.Log($"[UpgradeSim] Round {round} failed — stopping progression here.");
            return;
        }

        upgradeCanvas.enabled = true;
        upgradePanel.SetActive(true);

        if (type == RoundType.MobWave)
            SimulateDraft();
        else
            SimulateTacticalTriangle();
    }

    public void SelectUpgrade(int index)
    {
        IDraftOption chosen = currentDraft[index];
        if (chosen == null)
            return;

        chosen.Select();

        if (chosen.ConsumesRound)
        {
            roundSystem.StartNextRound();
            upgradeCanvas.enabled = false;
        }
    }

    void PopulateSlots(List<IDraftOption> options)
    {
        for (int i = 0; i < upgradeSlots.Length; i++)
        {
            if (i >= options.Count)
            {
                upgradeSlots[i].gameObject.SetActive(false);
                currentDraft[i] = null;
                continue;
            }

            upgradeSlots[i].gameObject.SetActive(true);
            currentDraft[i] = options[i];
            upgradeSlots[i].SetData(options[i]);
        }
    }

    // --- Normal draft ---

    void SimulateDraft()
    {
        List<IDraftOption> pool = BuildDraftPool();
        List<IDraftOption> chosenOptions = new();

        for (int i = 0; i < passiveDraftQuantity && i < upgradeSlots.Length; i++)
        {
            IDraftOption chosen;

            if (UnityEngine.Random.value < statUpChance)
                chosen = CreateRandomStatUp();
            else if (pool.Count > 0)
                chosen = PickWeightedAndRemove(pool);
            else
                chosen = CreateRandomStatUp();

            chosenOptions.Add(chosen);
        }

        PopulateSlots(chosenOptions);
    }

    IDraftOption PickWeightedAndRemove(List<IDraftOption> pool)
    {
        if (pool.Count == 0)
            return null;

        float totalWeight = 0f;
        for (int i = 0; i < pool.Count; i++)
            totalWeight += pool[i].CurrentLevel > 0 ? ownedOptionWeightMultiplier : 1f;

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < pool.Count; i++)
        {
            cumulative += pool[i].CurrentLevel > 0 ? ownedOptionWeightMultiplier : 1f;
            if (roll <= cumulative)
            {
                IDraftOption chosen = pool[i];
                pool.RemoveAt(i);
                return chosen;
            }
        }

        IDraftOption last = pool[^1];
        pool.RemoveAt(pool.Count - 1);
        return last;
    }

    IDraftOption CreateRandomStatUp()
    {
        StatUpDefinition definition = statUpDB.definitions[UnityEngine.Random.Range(0, statUpDB.definitions.Length)];
        return new StatUpDraftOption(definition, statUpDB.tier, playerHealth.Stats, playerHealth);
    }

    List<IDraftOption> BuildDraftPool()
    {
        List<IDraftOption> pool = new();
        bool invFull = !passInventory.HasFreeSlot;

        foreach (var passive in passiveDB.AvailablePassives)
        {
            int passLvl = passInventory.GetLevel(passive);
            if (invFull && passLvl == 0) continue;
            if (passLvl < passive.MaxLevel)
                pool.Add(new PassiveDraftOption(passive, passInventory));
        }

        foreach (var spell in spellDB.AvailableSpells)
            if (spellInventory.IsEquipped(spell) && spellInventory.GetLevel(spell) < spell.MaxLevel)
                pool.Add(new SpellDraftOption(spell, spellInventory));

        if (equippedWeapon != null && equippedWeaponData != null && equippedWeapon.CurrentLevel < equippedWeaponData.MaxLevel)
            pool.Add(new WeaponDraftOption(equippedWeaponData, equippedWeapon));

        return pool;
    }

    // --- Tactical Triangle ---

    void SimulateTacticalTriangle()
    {
        List<IDraftOption> options = new();

        bool canGainSpell = spellInventory.HasFreeSlot && HasUnownedSpell();

        if (canGainSpell)
            options.Add(new TriangleOptionDraftOption("Gain Spell", "Learn a brand new spell.", SimulateGainSpell, spellIcon));

        if (!canGainSpell)
            options.Add(new TriangleOptionDraftOption("Upgrade", "Level up one of your existing upgrades.", SimulateDraft, upgradeIcon));

        if (passInventory.Equipped.Count > 0)
        {
            options.Add(new TriangleOptionDraftOption("Swap", "Replace one of your passives with a new upgrade.", ShowSwapDraft, swapIcon));
            options.Add(new TriangleOptionDraftOption("Sacrifice", "Destroy a passive to grant 2 level-ups elsewhere.", ShowSacrificeDraft, sacrificeIcon));
        }

        if (options.Count == 0)
        {
            roundSystem.StartNextRound();
            upgradeCanvas.enabled = false;
            return;
        }

        PopulateSlots(options);
    }

    bool HasUnownedSpell()
    {
        foreach (var spell in spellDB.AvailableSpells)
            if (!spellInventory.IsEquipped(spell))
                return true;
        return false;
    }

    void ShowSwapDraft()
    {
        List<IDraftOption> options = new();
        foreach (var skill in passInventory.Equipped)
            if (skill != null)
                options.Add(new SwapPassiveDraftOption(skill, passInventory, SimulateDraft));

        PopulateSlots(options);
    }

    void ShowSacrificeDraft()
    {
        List<IDraftOption> options = new();
        foreach (var skill in passInventory.Equipped)
            if (skill != null)
                options.Add(new SacrificePassiveDraftOption(skill, passInventory, this));

        PopulateSlots(options);
    }

    void SimulateGainSpell()
    {
        List<SpellDataSO> unowned = new();
        foreach (var spell in spellDB.AvailableSpells)
            if (!spellInventory.IsEquipped(spell))
                unowned.Add(spell);

        List<IDraftOption> options = new();
        for (int i = 0; i < upgradeSlots.Length && unowned.Count > 0; i++)
        {
            int pick = UnityEngine.Random.Range(0, unowned.Count);
            options.Add(new NewSpellDraftOption(unowned[pick], spellInventory));
            unowned.RemoveAt(pick);
        }

        PopulateSlots(options);
    }

    // --- Sacrifice ---

    public void ShowSacrificeResults(List<LevelUpResult> results)
    {
        upgradePanel.SetActive(false);
        sacrificeResultsPanel.Show(results);
    }

    public void CloseSacrificeResults()
    {
        sacrificeResultsPanel.Close();
        roundSystem.StartNextRound();
        upgradeCanvas.enabled = false;
    }

    public List<LevelUpResult> GrantRandomLevelUps(int count, PassiveDataSO excludePassive)
    {
        List<LevelUpResult> results = new();

        for (int i = 0; i < count; i++)
        {
            var targets = BuildLevelUpTargets(excludePassive);
            if (targets.Count == 0)
                break;

            var chosen = targets[UnityEngine.Random.Range(0, targets.Count)];
            chosen.Apply.Invoke();
            results.Add(new LevelUpResult(chosen.Icon, chosen.Name, chosen.Description, chosen.Tier, chosen.FromLevel, chosen.FromLevel + 1));
        }

        return results;
    }

    List<LevelUpTarget> BuildLevelUpTargets(PassiveDataSO excludePassive)
    {
        List<LevelUpTarget> targets = new();

        foreach (var skill in passInventory.Equipped)
        {
            if (skill == null || skill.Data == excludePassive) continue;
            if (skill.CurrentLevel >= skill.Data.MaxLevel) continue;

            var data = skill.Data;
            int fromLevel = skill.CurrentLevel;
            int nextLevel = fromLevel + 1;
            targets.Add(new LevelUpTarget(
                () => passInventory.EquipAtLevel(data, nextLevel),
                data.Icon, data.PassiveName, skill.BuildDescription(fromLevel, nextLevel), data.Tier, fromLevel));
        }

        if (equippedWeapon != null && equippedWeaponData != null && equippedWeapon.CurrentLevel < equippedWeaponData.MaxLevel)
        {
            int fromLevel = equippedWeapon.CurrentLevel;
            int nextLevel = fromLevel + 1;
            targets.Add(new LevelUpTarget(
                () => equippedWeapon.ApplyLevel(nextLevel),
                equippedWeaponData.WeaponIcon, equippedWeaponData.WeaponName, new WeaponDraftOption(equippedWeaponData, equippedWeapon).Description, equippedWeaponData.WeaponTier, fromLevel));
        }

        foreach (var spell in spellInventory.Equipped)
        {
            if (spell == null) continue;
            if (spell.CurrentLevel >= spell.Data.MaxLevel) continue;

            var data = spell.Data;
            int fromLevel = spell.CurrentLevel;
            int nextLevel = fromLevel + 1;
            targets.Add(new LevelUpTarget(
                () => spellInventory.LevelUp(data, nextLevel),
                data.Icon, data.SpellName, spell.BuildDescription(fromLevel, nextLevel), data.Tier, fromLevel));
        }

        return targets;
    }
}
