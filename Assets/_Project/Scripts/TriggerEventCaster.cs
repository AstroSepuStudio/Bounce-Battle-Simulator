using System;
using System.Collections.Generic;
using UnityEngine;

public class TriggerEventCaster : MonoBehaviour
{
    [SerializeField] LayerMask includeLayers = ~0;
    [SerializeField] float perTargetCooldown = 0.2f;

    GameObject ignoreRoot;
    readonly Dictionary<Collider2D, float> lastEnterTime = new();

    public event Action<Collider2D> OnTriggerEnter;
    public event Action<Collider2D> OnTriggerExit;

    public void SetIgnoreRoot(BallHealth root)
    {
        ignoreRoot = root.gameObject;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!PassesFilter(other))
            return;

        if (lastEnterTime.TryGetValue(other, out float lastTime) && 
            Time.time - lastTime < perTargetCooldown)
            return;

        lastEnterTime[other] = Time.time;
        OnTriggerEnter?.Invoke(other);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!PassesFilter(other))
            return;

        OnTriggerExit?.Invoke(other);
    }

    bool PassesFilter(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & includeLayers) == 0)
            return false;
        if (ignoreRoot != null)
        {
            if (other.CompareTag(ignoreRoot.tag))
                return false;
            if (other.gameObject == ignoreRoot || other.transform.IsChildOf(ignoreRoot.transform))
                return false;
        }
        return true;
    }
}
