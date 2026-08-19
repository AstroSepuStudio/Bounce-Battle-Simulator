using UnityEngine;
using UnityEngine.UI;

public class LevelPointUI : MonoBehaviour
{
    [SerializeField] Image pointImg;
    [SerializeField] CanvasGroup group;

    public void Show()
    {
        gameObject.SetActive(true);
        SetLevelPointEnabled(false);
    }

    public void Hide() => gameObject.SetActive(false);

    public void SetLevelPointEnabled(bool enabled)
        => pointImg.enabled = enabled;
}
