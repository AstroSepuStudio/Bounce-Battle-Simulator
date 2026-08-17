using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Status Effects/Coldness")]
public class ColdnessStatusEffectSO : StatusEffectSO
{
    [Header("Coldness")]
    public SlownessStatusEffectSO SlownessEffect;
    public StatusEffectSO FreezeEffect;

    public override void OnApplied(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlowStack(manager, instance);

    public override void OnStackAdded(StatusEffectManager manager, ActiveStatusEffect instance) => ApplySlowStack(manager, instance);

    public override void OnMaxStacksReached(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        if (FreezeEffect != null)
            manager.ApplyEffect(FreezeEffect, instance.Source);

        instance.Stacks = 1;
    }

    void ApplySlowStack(StatusEffectManager manager, ActiveStatusEffect instance)
    {
        if (SlownessEffect != null)
            manager.ApplyEffect(SlownessEffect, instance.Source);
    }
}
