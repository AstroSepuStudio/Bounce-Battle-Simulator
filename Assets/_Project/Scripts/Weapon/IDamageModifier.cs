public interface IDamageModifier
{
    float GetDamageMultiplier(BallRig target, HitSourceType sourceType);
}

public interface IOnHitTrigger
{
    bool TryTriggerExtraHit(BallRig target, HitSourceType sourceType);
}

public interface IExecuteChecker
{
    bool TryExecute(BallRig target, HitSourceType sourceType);
}
