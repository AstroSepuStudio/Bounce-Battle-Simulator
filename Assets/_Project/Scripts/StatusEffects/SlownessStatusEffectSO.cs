using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Status Effects/Slowness")]
public class SlownessStatusEffectSO : StatusEffectSO
{
    [Header("Slowness")]
    public float SlowPercentPerStack = 0.05f;

    public override void OnApplied(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlow(manager, instance);

    public override void OnStackAdded(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlow(manager, instance);

    public override void OnRemoved(StatusEffectManager manager, ActiveStatusEffect instance) =>
        manager.SetStatModifier(ModifiableStat.CruiseSpeed, this, 0f);

    void ApplySlow(StatusEffectManager manager, ActiveStatusEffect instance) =>
        manager.SetStatModifier(ModifiableStat.CruiseSpeed, this, -SlowPercentPerStack * instance.Stacks);
}
