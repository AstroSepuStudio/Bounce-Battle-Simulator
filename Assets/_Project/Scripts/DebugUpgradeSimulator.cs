using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugUpgradeSimulator : MonoBehaviour
{
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] int maxSpells = 4;
    [SerializeField] float nextRoundDelay = 2f;

    static readonly string[] DummyPassivePool = { "Kinetic Plating", "Combustion Engine", "Shatterpoint", "Static Field", "Greed is Good" };
    static readonly string[] DummySpellPool = { "Windwhirl", "Healing Ward", "Meteor Strike", "Glacial Wall", "Orbital Laser" };

    readonly List<string> equippedPassives = new();
    readonly List<string> equippedSpells = new();

    void OnEnable()
    {
        roundSystem.OnRoundEnded += HandleRoundEnded;
    }

    void OnDisable()
    {
        roundSystem.OnRoundEnded -= HandleRoundEnded;
    }

    void Start()
    {
        roundSystem.StartNextRound();
    }

    void HandleRoundEnded(int round, RoundType type, RoundOutcome outcome)
    {
        Debug.Log($"[UpgradeSim] Round {round} ended ({type}) — {outcome}");

        if (outcome != RoundOutcome.Cleared)
        {
            Debug.Log($"[UpgradeSim] Round {round} failed — stopping progression here.");
            return;
        }

        if (type == RoundType.MobWave)
            SimulatePassiveDraft(round);
        else
            SimulateTacticalTriangle();

        StartCoroutine(AdvanceAfterDelay());
    }

    IEnumerator AdvanceAfterDelay()
    {
        yield return new WaitForSeconds(nextRoundDelay);
        roundSystem.StartNextRound();
    }

    void SimulatePassiveDraft(int round)
    {
        string[] offered = PickRandomDistinct(DummyPassivePool, 3);
        string picked = offered[Random.Range(0, offered.Length)];
        equippedPassives.Add(picked);

        Debug.Log($"[UpgradeSim] Round {round} draft offered [{string.Join(", ", offered)}] — picked '{picked}'. Passives now: [{string.Join(", ", equippedPassives)}]");
    }

    void SimulateTacticalTriangle()
    {
        bool canGainSpell = equippedSpells.Count < maxSpells;
        bool canSacrifice = equippedPassives.Count > 0;

        List<string> options = new() { "Swap" };
        if (canGainSpell) options.Add("GainSpell");
        if (canSacrifice) options.Add("Sacrifice");

        string choice = options[Random.Range(0, options.Count)];

        switch (choice)
        {
            case "GainSpell":
                SimulateGainSpell();
                break;
            case "Sacrifice":
                SimulateSacrifice();
                break;
            case "Swap":
                SimulateSwap();
                break;
        }
    }

    void SimulateGainSpell()
    {
        string[] offered = PickRandomDistinct(DummySpellPool, 3);
        string picked = offered[Random.Range(0, offered.Length)];
        equippedSpells.Add(picked);

        Debug.Log($"[UpgradeSim] Chose GAIN SPELL — offered [{string.Join(", ", offered)}] — picked '{picked}'. Spells now: [{string.Join(", ", equippedSpells)}] ({equippedSpells.Count}/{maxSpells})");
    }

    void SimulateSacrifice()
    {
        int index = Random.Range(0, equippedPassives.Count);
        string sacrificed = equippedPassives[index];
        equippedPassives.RemoveAt(index);

        Debug.Log($"[UpgradeSim] Chose SACRIFICE — destroyed '{sacrificed}', granting 2 level-ups distributed among remaining passives: [{string.Join(", ", equippedPassives)}]");
    }

    void SimulateSwap()
    {
        if (equippedPassives.Count == 0)
        {
            Debug.Log("[UpgradeSim] Chose SWAP — no passives to swap, no-op");
            return;
        }

        int index = Random.Range(0, equippedPassives.Count);
        string removed = equippedPassives[index];
        string replacement = DummyPassivePool[Random.Range(0, DummyPassivePool.Length)];
        equippedPassives[index] = replacement;

        Debug.Log($"[UpgradeSim] Chose SWAP — replaced '{removed}' with '{replacement}'. Passives now: [{string.Join(", ", equippedPassives)}]");
    }

    string[] PickRandomDistinct(string[] pool, int count)
    {
        List<string> shuffled = new(pool);
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }
        return shuffled.GetRange(0, Mathf.Min(count, shuffled.Count)).ToArray();
    }
}
