using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusEffectIconUI : MonoBehaviour
{
    [SerializeField] Image iconImage;
    [SerializeField] TextMeshProUGUI stackText;

    public void Initialize(StatusEffectSO data)
    {
        if (iconImage != null)
        {
            iconImage.sprite = data.Icon;
            iconImage.color = data.IconColor;
        }
    }

    public void SetStacks(int stacks)
    {
        if (stackText == null) return;

        stackText.gameObject.SetActive(stacks > 1);
        stackText.text = stacks.ToString();
    }
}
