using System.Collections.Generic;
using UnityEngine;

public class WallBouncer : MonoBehaviour
{
    [SerializeField] float bounceTime = 1f;
    [SerializeField] float bounceForce = 2f;
    [SerializeField] Vector2 bounceDirection;

    readonly Dictionary<GameObject, float> triggerTime = new();

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (triggerTime.ContainsKey(collision.gameObject))
        {
            triggerTime[collision.gameObject] += Time.deltaTime;

            if (triggerTime[collision.gameObject] > bounceTime)
                collision.attachedRigidbody.AddForce(bounceDirection * bounceForce, ForceMode2D.Impulse);
        }
        else
        {
            triggerTime.Add(collision.gameObject, 0);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (triggerTime.ContainsKey(collision.gameObject))
            triggerTime.Remove(collision.gameObject);
    }
}
