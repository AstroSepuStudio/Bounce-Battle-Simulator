using UnityEngine;

public class MaceProt : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 5f;

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, rotationSpeed * Time.deltaTime));
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IHittable hittable))
        {
            Vector2 dir = collision.transform.position - transform.position;
            hittable.ReceiveHit(rotationSpeed / 20 * dir.normalized);
        }
    }
}
