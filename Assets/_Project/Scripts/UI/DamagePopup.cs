using System;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshPro label;
    [SerializeField] string critIconTag = "<sprite name=\"crit_icon\">";

    [Header("Aniamtion")]
    [SerializeField] float floatSpeed = 1.5f;
    [SerializeField] float lifetime = 0.8f;
    [SerializeField] float launchSpeed = 3f;
    [SerializeField] float launchAngleVarianceDegrees = 35f;
    [SerializeField] float gravity = 9f;

    [Header("Scale")]
    [SerializeField] float minDamageForScale = 1f;
    [SerializeField] float maxDamageForScale = 100f;
    [SerializeField] float minScale = 0.7f;
    [SerializeField] float maxScale = 1.6f;
    [SerializeField] AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0.5f, 0.15f, 1.2f);

    [SerializeField] AnimationCurve alphaCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    Color baseColor;
    float timer;
    float sizeMultiplier = 1f;
    Vector3 velocity;
    Action<DamagePopup> releaseCallback;

    public void Play(Vector3 worldPosition, float damage, Color color, bool isCrit, Action<DamagePopup> onComplete)
    {
        if (damage < 1) damage = 1;

        string text = isCrit ? $"{critIconTag}{Mathf.RoundToInt(damage)}" : Mathf.RoundToInt(damage).ToString();
        Play(worldPosition, text, color, onComplete);

        float t = Mathf.InverseLerp(minDamageForScale, maxDamageForScale, damage);
        sizeMultiplier = Mathf.Lerp(minScale, maxScale, Mathf.Clamp01(t));
    }

    public void Play(Vector3 worldPosition, string message, Action<DamagePopup> onComplete)
        => Play(worldPosition, message, Color.white, onComplete);

    public void Play(Vector3 worldPosition, string message, Color color, Action<DamagePopup> onComplete)
    {
        releaseCallback = onComplete;
        timer = 0f;
        sizeMultiplier = 1f;

        transform.position = worldPosition;
        transform.localScale = Vector3.one * scaleCurve.Evaluate(0f);

        float angle = 90f + UnityEngine.Random.Range(-launchAngleVarianceDegrees, launchAngleVarianceDegrees);
        float radians = angle * Mathf.Deg2Rad;
        velocity = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * launchSpeed;

        baseColor = color;
        label.text = message;
        label.color = baseColor;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / lifetime);

        velocity.y -= gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;

        transform.localScale = scaleCurve.Evaluate(t) * sizeMultiplier * Vector3.one;

        Color c = baseColor;
        c.a = alphaCurve.Evaluate(t);
        label.color = c;

        if (timer >= lifetime)
            releaseCallback?.Invoke(this);
    }
}
