using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] Button[] constantBtns;

    [SerializeField] RectTransform mainWindow;
    [SerializeField] float slideDuration = 0.3f;
    [SerializeField] AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] float offscreenOffset = 1500f;

    readonly Stack<RectTransform> windowStack = new();
    Coroutine slideRoutine;

    void Awake()
    {
        windowStack.Push(mainWindow);
    }

    public void OpenWindow(RectTransform window)
    {
        if (slideRoutine != null || windowStack.Peek() == window)
            return;

        RectTransform current = windowStack.Peek();
        windowStack.Push(window);
        slideRoutine = StartCoroutine(RunTransition(SlideTransition(current, window, forward: true)));
    }

    public void GoBack()
    {
        if (slideRoutine != null || windowStack.Count <= 1)
            return;

        RectTransform current = windowStack.Pop();
        RectTransform previous = windowStack.Peek();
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
        List<RectTransform> windows = new(windowStack);
        int mainIndex = windows.Count - 1;

        float[] startX = new float[windows.Count];
        float[] targetX = new float[windows.Count];
        for (int i = 0; i < windows.Count; i++)
        {
            startX[i] = windows[i].offsetMin.x;
            targetX[i] = i == mainIndex ? 0f : offscreenOffset;
        }

        float t = 0f;
        while (t < slideDuration)
        {
            t += Time.unscaledDeltaTime;
            float eased = easeCurve.Evaluate(Mathf.Clamp01(t / slideDuration));
            for (int i = 0; i < windows.Count; i++)
                SetOffsetX(windows[i], Mathf.Lerp(startX[i], targetX[i], eased));
            yield return null;
        }

        for (int i = 0; i < windows.Count; i++)
            SetOffsetX(windows[i], targetX[i]);

        while (windowStack.Count > 1)
            windowStack.Pop();
    }

    IEnumerator SlideTransition(RectTransform outgoing, RectTransform incoming, bool forward)
    {
        float outgoingStartX = outgoing.offsetMin.x;
        float outgoingTargetX = forward ? -offscreenOffset : offscreenOffset;
        float incomingStartX = incoming.offsetMin.x;
        const float incomingTargetX = 0f;

        float t = 0f;
        while (t < slideDuration)
        {
            t += Time.unscaledDeltaTime;
            float eased = easeCurve.Evaluate(Mathf.Clamp01(t / slideDuration));

            SetOffsetX(outgoing, Mathf.Lerp(outgoingStartX, outgoingTargetX, eased));
            SetOffsetX(incoming, Mathf.Lerp(incomingStartX, incomingTargetX, eased));

            yield return null;
        }

        SetOffsetX(outgoing, outgoingTargetX);
        SetOffsetX(incoming, incomingTargetX);
    }

    void SetOffsetX(RectTransform rt, float x)
    {
        rt.offsetMin = new Vector2(x, rt.offsetMin.y);
        rt.offsetMax = new Vector2(x, rt.offsetMax.y);
    }
}
