using NUnit.Framework.Interfaces;
using System;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] TextMeshPro label;
    [SerializeField] float floatSpeed = 1.5f;
    [SerializeField] float lifetime = 0.8f;
    [SerializeField] AnimationCurve alphaCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    [SerializeField] AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0.5f, 0.15f, 1.2f);
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Color critColor = Color.yellow;

    Color baseColor;
    float timer;
    Action<DamagePopup> releaseCallback;

    public void Play(Vector3 worldPosition, float damage, bool isCrit, Action<DamagePopup> onComplete)
        => Play(worldPosition, 
            Mathf.RoundToInt(damage).ToString(), 
            isCrit? critColor : normalColor, onComplete);

    public void Play(Vector3 worldPosition, string message, Action<DamagePopup> onComplete)
        => Play(worldPosition, message, Color.white, onComplete);

    public void Play(Vector3 worldPosition, string message, Color color, Action<DamagePopup> onComplete)
    {
        releaseCallback = onComplete;
        timer = 0f;

        transform.position = worldPosition;
        transform.localScale = Vector3.one * scaleCurve.Evaluate(0f);

        baseColor = color;
        label.text = message;
        label.color = baseColor;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / lifetime);

        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
        transform.localScale = Vector3.one * scaleCurve.Evaluate(t);

        Color c = baseColor;
        c.a = alphaCurve.Evaluate(t);
        label.color = c;

        if (timer >= lifetime)
            releaseCallback?.Invoke(this);
    }
}
