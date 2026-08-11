using UnityEngine;

public interface ICollisionReactiveEffect
{
    void OnOwnerCollision(StatusEffectManager manager, ActiveStatusEffect instance, Collision2D collision);
}
