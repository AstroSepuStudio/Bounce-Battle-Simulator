using UnityEngine;

public class UIWindow : MonoBehaviour
{
    [SerializeField] Vector3 defaultPosition = new (1500, 0, 0);

    public bool IsOpen { get; private set; } = false;

    public RectTransform RectTransform { get; private set; }

    private void Awake()
    {
        RectTransform = RectTransform != null ? RectTransform : GetComponent<RectTransform>();
        RectTransform.anchoredPosition = defaultPosition;
    }

    public void ResetPosition() => RectTransform.anchoredPosition = Vector2.zero;
    public void OpenWindow() => IsOpen = true;
    public void CloseWindow() => IsOpen = false;

#if UNITY_EDITOR
    [ContextMenu("Move to default position")]
    public void MoveToDefaultPosition()
    {
        RectTransform = RectTransform != null ? RectTransform : GetComponent<RectTransform>();
        RectTransform.anchoredPosition = defaultPosition;
    }

    [ContextMenu("Move to center")]
    public void MoveToCenter()
    {
        RectTransform = RectTransform != null ? RectTransform : GetComponent<RectTransform>();
        RectTransform.anchoredPosition = Vector2.zero;
    }
#endif
}
