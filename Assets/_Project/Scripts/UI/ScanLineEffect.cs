using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ScanLineEffect : MonoBehaviour
{
    [SerializeField] RectTransform lineRect;
    [SerializeField] RectTransform bounds;
    [SerializeField] float travelDuration = 0.6f;
    [SerializeField] float minDelay = 1.5f;
    [SerializeField] float maxDelay = 4f;
    [SerializeField] AnimationCurve travelCurve = AnimationCurve.Linear(0, 0, 1, 1);
    [SerializeField] bool useUnscaledTime = true;
    [SerializeField] bool autoStart = true;

    Coroutine loopRoutine;

    void Awake()
    {
        if (bounds == null)
            bounds = transform.parent as RectTransform;

        SetLineAlpha(0f);
    }

    void Start()
    {
        if (autoStart)
            StartLoop();
    }

    public void StartLoop()
    {
        if (loopRoutine != null)
            return;
        loopRoutine = StartCoroutine(LoopRoutine());
    }

    public void StopLoop()
    {
        if (loopRoutine == null)
            return;
        StopCoroutine(loopRoutine);
        loopRoutine = null;
        SetLineAlpha(0f);
    }

    IEnumerator LoopRoutine()
    {
        while (true)
        {
            float delay = Random.Range(minDelay, maxDelay);
            yield return Wait(delay);
            yield return PlaySweep();
        }
    }

    IEnumerator PlaySweep()
    {
        float topWorldY = GetWorldEdgeY(1f);
        float bottomWorldY = GetWorldEdgeY(0f);

        SetLineAlpha(1f);

        float t = 0f;
        while (t < travelDuration)
        {
            t += DeltaTime();
            float eased = travelCurve.Evaluate(Mathf.Clamp01(t / travelDuration));
            float worldY = Mathf.Lerp(topWorldY, bottomWorldY, eased);
            SetLineWorldY(worldY);
            yield return null;
        }

        SetLineWorldY(bottomWorldY);
        SetLineAlpha(0f);
    }

    float GetWorldEdgeY(float normalizedY)
    {
        Vector3[] corners = new Vector3[4];
        bounds.GetWorldCorners(corners);
        float bottom = corners[0].y;
        float top = corners[1].y;
        return Mathf.Lerp(bottom, top, normalizedY);
    }

    void SetLineWorldY(float worldY)
    {
        Vector3 pos = lineRect.position;
        pos.y = worldY;
        lineRect.position = pos;
    }

    IEnumerator Wait(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += DeltaTime();
            yield return null;
        }
    }

    float DeltaTime() => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

    void SetLineY(float y)
    {
        lineRect.anchoredPosition = new Vector2(lineRect.anchoredPosition.x, y);
    }

    void SetLineAlpha(float alpha)
    {
        if (lineRect.TryGetComponent(out CanvasGroup group))
            group.alpha = alpha;
        else if (lineRect.TryGetComponent(out UnityEngine.UI.Graphic graphic))
        {
            Color c = graphic.color;
            c.a = alpha;
            graphic.color = c;
        }
    }
}
