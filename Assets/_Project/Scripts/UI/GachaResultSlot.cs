using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaResultSlot : MonoBehaviour
{
    [SerializeField] Image iconImg;
    [SerializeField] TextMeshProUGUI nameTxt;
    [SerializeField] TextMeshProUGUI descriptionTxt;
    [SerializeField] TextMeshProUGUI lvlTxT;

    public void SetData(GachaPullResult result)
    {
        iconImg.sprite = result.Weapon.WeaponIcon;
        nameTxt.text = result.Weapon.WeaponName;
        descriptionTxt.text = result.Weapon.Description;

        if (result.WasNew)
            lvlTxT.text = DescriptionFormat.LevelRange(0, result.NewLevel);
        else if (result.LeveledUp)
            lvlTxT.text = DescriptionFormat.LevelRange(result.NewLevel - 1, result.NewLevel);
        else if (result.ConvertedToEssence)
            lvlTxT.text = $"+{result.EssenceGained} Essence";
    }
}
