using UnityEngine;

public interface IHittable
{
    void ReceiveHit(Vector2 impulse);
}
