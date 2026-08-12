using UnityEngine;

public class ActiveStatusEffect
{
    public StatusEffectSO Data { get; }
    public BallRig Source { get; set; }
    public int Stacks { get; internal set; }
    public float RemainingDuration { get; internal set; }
    public float TickTimer { get; internal set; }

    public ActiveStatusEffect(StatusEffectSO data, BallRig source)
    {
        Data = data;
        Source = source;
        Stacks = 0;
        RemainingDuration = data.Duration;
        TickTimer = data.TickDeltaTime;
    }
}
