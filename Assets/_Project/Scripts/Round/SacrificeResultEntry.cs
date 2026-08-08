using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SacrificeResultEntry : MonoBehaviour
{
    [SerializeField] Image iconImg;
    [SerializeField] Image borderImg;
    [SerializeField] TextMeshProUGUI nameTxt;
    [SerializeField] TextMeshProUGUI levelTxt;
    [SerializeField] TextMeshProUGUI descriptionTxt;

    public void SetData(LevelUpResult result)
    {
        iconImg.sprite = result.Icon;
        nameTxt.text = result.Name;
        descriptionTxt.text = result.Description;
        levelTxt.text = DescriptionFormat.LevelRange(result.FromLevel, result.ToLevel);

        Color tierColor = ColorUtility.GetColor(result.Tier);
        nameTxt.color = tierColor;
        borderImg.color = tierColor;
    }
}
