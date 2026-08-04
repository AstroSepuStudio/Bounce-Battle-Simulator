using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeSelectionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Canvas upgradeCanvas;
    [SerializeField] UpgradeSlot[] upgradeSlots;
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] BallHealth playerHealth;

    [Header("Passive")]
    [SerializeField] PassiveInventory passInventory;
    [SerializeField] PassiveDB passiveDB;

    [Header("Stat Up")]
    [SerializeField] StatUpDB statUpDB;
    [SerializeField] float statUpChance = 0.05f;

    [SerializeField] float nextRoundDelay = 2f;

    IDraftOption[] currentDraft;
    IWeapon equippedWeapon;
    WeaponDataSO equippedWeaponData;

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
        Debug.Log($"[UpgradeSim] Round {round} ended ({type}) — {outcome}");

        if (outcome != RoundOutcome.Cleared)
        {
            Debug.Log($"[UpgradeSim] Round {round} failed — stopping progression here.");
            return;
        }

        upgradeCanvas.enabled = true;

        if (type == RoundType.MobWave)
            SimulateDraft();
        else
            SimulateTacticalTriangle();
    }

    public void SelectUpgrade(int index)
    {
        currentDraft[index]?.Select();
        roundSystem.StartNextRound();
        upgradeCanvas.enabled = false;
    }

    IEnumerator AdvanceAfterDelay()
    {
        yield return new WaitForSeconds(nextRoundDelay);
        roundSystem.StartNextRound();
    }

    void SimulateDraft()
    {
        List<IDraftOption> pool = BuildDraftPool();

        for (int i = 0; i < upgradeSlots.Length; i++)
        {
            IDraftOption chosen;

            if (Random.value < statUpChance)
            {
                chosen = CreateRandomStatUp();
            }
            else if (pool.Count > 0)
            {
                int pick = Random.Range(0, pool.Count);
                chosen = pool[pick];
                pool.RemoveAt(pick);
            }
            else
            {
                chosen = CreateRandomStatUp();
            }

            currentDraft[i] = chosen;
            upgradeSlots[i].gameObject.SetActive(true);
            upgradeSlots[i].SetData(chosen);
        }
    }

    IDraftOption CreateRandomStatUp()
    {
        StatUpDefinition definition = statUpDB.definitions[Random.Range(0, statUpDB.definitions.Length)];
        return new StatUpDraftOption(definition, statUpDB.tier, playerHealth.Stats, playerHealth);
    }

    List<IDraftOption> BuildDraftPool()
    {
        List<IDraftOption> pool = new();

        foreach (var passive in passiveDB.AvailablePassives)
            if (passInventory.GetLevel(passive) < passive.maxLevel)
                pool.Add(new PassiveDraftOption(passive, passInventory));

        if (equippedWeapon != null && equippedWeaponData != null && equippedWeapon.CurrentLevel < equippedWeaponData.maxLevel)
            pool.Add(new WeaponDraftOption(equippedWeaponData, equippedWeapon));

        return pool;
    }

    void SimulateTacticalTriangle()
    {
        bool canGainSpell = true;
        bool canSacrifice = passInventory.Equipped.Count > 0;

        List<string> options = new() { "Swap" };
        if (canGainSpell) options.Add("GainSpell");
        if (canSacrifice) options.Add("Sacrifice");

        string choice = options[Random.Range(0, options.Count)];

        switch (choice)
        {
            case "GainSpell": SimulateGainSpell(); break;
            case "Sacrifice": SimulateSacrifice(); break;
            case "Swap": SimulateSwap(); break;
        }
    }

    void SimulateGainSpell() => Debug.Log("[UpgradeSim] Chose GAIN SPELL");
    void SimulateSacrifice() => Debug.Log("[UpgradeSim] Chose SACRIFICE");
    void SimulateSwap() => Debug.Log("[UpgradeSim] Chose SWAP");
}
