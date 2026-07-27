using UnityEngine;

public class RoundClearHealer : MonoBehaviour
{
    [SerializeField] RoundSystem roundSystem;
    [SerializeField] BallHealth playerHealth;

    void OnEnable() => roundSystem.OnRoundEnded += HandleRoundEnded;
    void OnDisable() => roundSystem.OnRoundEnded -= HandleRoundEnded;

    void HandleRoundEnded(int round, RoundType type, RoundOutcome outcome)
    {
        if (outcome != RoundOutcome.Cleared)
            return;

        float healPercent = type == RoundType.Boss
            ? playerHealth.Stats.HealPercentOnBossClear
            : playerHealth.Stats.HealPercentOnMobClear;

        if (healPercent <= 0f)
            return;

        float healAmount = playerHealth.Stats.MaxHP * healPercent;
        playerHealth.Heal(healAmount);

        Debug.Log($"[RoundClearHealer] Round {round} ({type}) cleared — healed {healAmount:0} HP ({healPercent:P0} of max)");
    }
}
