using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways] // Updates in Edit Mode so you can test resolution shifts in the Editor
public class AdaptiveLayoutSpacing : MonoBehaviour
{
    [Header("Aspect Ratio Anchor Targets")]
    [Tooltip("Default Aspect Ratio (e.g. 9:16 = 0.5625)")]
    [SerializeField] private float defaultAspect = 9f / 16f;
    [Tooltip("Tall Aspect Ratio Target (e.g. 9:20 = 0.4500)")]
    [SerializeField] private float tallAspect = 9f / 20f;

    [Header("Spacing Values")]
    [SerializeField] private float spacingAt9v16 = 20f;
    [SerializeField] private float spacingAt9v20 = 60f;

    private HorizontalOrVerticalLayoutGroup linearLayout;
    private GridLayoutGroup gridLayout;

    private void Awake()
    {
        UpdateSpacing();
    }

    private void OnEnable()
    {
        UpdateSpacing();
    }

    private void OnRectTransformDimensionsChange()
    {
        UpdateSpacing();
    }

    [ContextMenu("Update Spacing Now")]
    public void UpdateSpacing()
    {
        float currentAspect = (float)Screen.width / Screen.height;
        float t = Mathf.InverseLerp(defaultAspect, tallAspect, currentAspect);
        float targetSpacing = Mathf.Lerp(spacingAt9v16, spacingAt9v20, t);

        if (linearLayout == null) linearLayout = GetComponent<HorizontalOrVerticalLayoutGroup>();
        if (linearLayout != null)
        {
            linearLayout.spacing = targetSpacing;
            return;
        }

        if (gridLayout == null) gridLayout = GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            gridLayout.spacing = new Vector2(targetSpacing, targetSpacing);
        }
    }
}
