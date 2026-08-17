using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Status Effects/Freeze")]
public class FreezeStatusEffectSO : StatusEffectSO
{
    public override void OnApplied(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        manager.Ball.StunLock.AddStun(instance);
    }

    public override void OnRemoved(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        manager.Ball.StunLock.RemoveStun(instance);
    }
}
