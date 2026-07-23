using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BallHealth))]
public class BounceBallComponent : MonoBehaviour, IHittable
{
    [SerializeField] float initPush = 5f;
    [SerializeField] float bounceSpeedLoss = 0.15f;
    [SerializeField] float speedRecoveryRate = 2f;
    [SerializeField] bool debugSpeed = false;
    [SerializeField] TextMeshPro speedTxt;
    Rigidbody2D rb;
    BallHealth health;
    Vector2 preCollisionVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<BallHealth>();
    }

    void Start()
    {
        Vector2 rand = Random.insideUnitCircle.normalized;
        rb.AddForce(rand * initPush, ForceMode2D.Impulse);
        if (debugSpeed)
            StartCoroutine(SpeedDebugCoroutine());
    }

    IEnumerator SpeedDebugCoroutine()
    {
        while (true)
        {
            float speed = Mathf.Round(rb.linearVelocity.magnitude * 10) / 10;
            speedTxt.text = speed.ToString();
            yield return null;
        }
    }

    void FixedUpdate()
    {
        preCollisionVelocity = rb.linearVelocity;
        float currentSpeed = rb.linearVelocity.magnitude;
        if (currentSpeed > 0.01f && currentSpeed < initPush)
        {
            float recoveredSpeed = Mathf.MoveTowards(currentSpeed, initPush, speedRecoveryRate * Time.fixedDeltaTime);
            rb.linearVelocity = rb.linearVelocity.normalized * recoveredSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        float impactSpeed = preCollisionVelocity.magnitude;

        if (collision.gameObject.CompareTag("Wall"))
        {
            health.ReceiveBounce(impactSpeed);
        }
        else if (collision.gameObject.TryGetComponent(out BallHealth otherHealth))
        {
            otherHealth.ReceiveBounce(impactSpeed);
        }

        if (rb.linearVelocity.magnitude >= initPush * (1 + bounceSpeedLoss))
            rb.linearVelocity *= 1f - bounceSpeedLoss;
    }

    public void ReceiveHit(Vector2 impulse)
    {
        rb.AddForce(impulse, ForceMode2D.Impulse);
        health.ReceiveBounce(impulse.magnitude);
    }
}
