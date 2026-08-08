using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeSlot : MonoBehaviour
{
    [SerializeField] int index = 0;
    [SerializeField] Image iconImg;
    [SerializeField] Image borderImg;
    [SerializeField] TextMeshProUGUI nameTxt;
    [SerializeField] TextMeshProUGUI descriptionTxt;
    [SerializeField] TextMeshProUGUI levelTxt;

    UpgradeSelectionManager manager;

    public void SetUp(UpgradeSelectionManager manager)
    {
        this.manager = manager;
    }

    public void SetData(IDraftOption option)
    {
        iconImg.sprite = option.Icon;
        nameTxt.text = option.DisplayName;
        descriptionTxt.text = option.Description;

        levelTxt.text = DescriptionFormat.LevelRange(option.CurrentLevel, option.NextLevel);

        Color tierColor = ColorUtility.GetColor(option.Tier);
        nameTxt.color = tierColor;
        borderImg.color = tierColor;
    }

    public void OnSelection()
    {
        manager.SelectUpgrade(index);
    }
}
