using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] Button[] constantBtns;

    [SerializeField] UIWindow mainWindow;
    [SerializeField] float slideDuration = 0.3f;
    [SerializeField] AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] float offscreenOffset = 1500f;

    readonly Stack<UIWindow> windowStack = new();
    Coroutine slideRoutine;

    private void Start()
    {
        OpenWindow(mainWindow);
    }

    public void OpenWindow(UIWindow window)
    {
        UIWindow current = windowStack.Count > 0? windowStack.Peek() : null;
        if (current != null && current == window) return;
        if (slideRoutine != null || window.IsOpen) return;

        window.OpenWindow();
        windowStack.Push(window);
        slideRoutine = StartCoroutine(RunTransition(SlideTransition(current, window, forward: true)));
    }

    public void GoBack()
    {
        if (slideRoutine != null || windowStack.Count <= 1)
            return;

        UIWindow current = windowStack.Pop();
        UIWindow previous = windowStack.Peek();
        current.CloseWindow();
        slideRoutine = StartCoroutine(RunTransition(SlideTransition(current, previous, forward: false)));
    }

    public void ClearToMain()
    {
        if (slideRoutine != null || windowStack.Count <= 1)
            return;

        slideRoutine = StartCoroutine(RunTransition(ClearRoutine()));
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void SetInteractableConstantButtons(bool enabled)
    {
        foreach (var btn in constantBtns)
        {
            btn.interactable = enabled;
        }
    }

    IEnumerator RunTransition(IEnumerator routine)
    {
        yield return StartCoroutine(routine);
        slideRoutine = null;
    }

    IEnumerator ClearRoutine()
    {
        List<UIWindow> windows = new(windowStack);
        int mainIndex = windows.Count - 1;

        float[] startX = new float[windows.Count];
        float[] targetX = new float[windows.Count];
        for (int i = 0; i < windows.Count; i++)
        {
            windows[i].CloseWindow();
            startX[i] = windows[i].RectTransform.offsetMin.x;
            targetX[i] = i == mainIndex ? 0f : offscreenOffset;
        }

        float t = 0f;
        while (t < slideDuration)
        {
            t += Time.unscaledDeltaTime;
            float eased = easeCurve.Evaluate(Mathf.Clamp01(t / slideDuration));
            for (int i = 0; i < windows.Count; i++)
                SetOffsetX(windows[i].RectTransform, Mathf.Lerp(startX[i], targetX[i], eased));
            yield return null;
        }

        for (int i = 0; i < windows.Count; i++)
            SetOffsetX(windows[i].RectTransform, targetX[i]);

        while (windowStack.Count > 1)
            windowStack.Pop();
    }

    IEnumerator SlideTransition(UIWindow outgoing, UIWindow incoming, bool forward)
    {
        RectTransform outR = outgoing != null ? outgoing.RectTransform : null;
        RectTransform inR = incoming != null ? incoming.RectTransform : null;
        if (outR == null && inR == null) yield break;

        float outgoingStartX = outgoing != null ? outR.offsetMin.x : 0;
        float outgoingTargetX = forward ? -offscreenOffset : offscreenOffset;
        float incomingStartX = inR.offsetMin.x;
        const float incomingTargetX = 0f;

        float t = 0f;
        while (t < slideDuration)
        {
            t += Time.unscaledDeltaTime;
            float eased = easeCurve.Evaluate(Mathf.Clamp01(t / slideDuration));

            if (outR != null) SetOffsetX(outR, Mathf.Lerp(outgoingStartX, outgoingTargetX, eased));
            if (inR != null) SetOffsetX(inR, Mathf.Lerp(incomingStartX, incomingTargetX, eased));

            yield return null;
        }

        if (outR != null) SetOffsetX(outR, outgoingTargetX);
        if (inR != null) SetOffsetX(inR, incomingTargetX);
    }

    void SetOffsetX(RectTransform rt, float x)
    {
        rt.offsetMin = new Vector2(x, rt.offsetMin.y);
        rt.offsetMax = new Vector2(x, rt.offsetMax.y);
    }
}
