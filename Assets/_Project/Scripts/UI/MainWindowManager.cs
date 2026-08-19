using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainWindowManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI weaponNameTxt;
    [SerializeField] TextMeshProUGUI weaponRarityTxt;
    [SerializeField] TextMeshProUGUI weaponLvlTxt;
    [SerializeField] Image weaponIconImg;

    public void OnWeaponChanged(WeaponDataSO weapon)
    {
        weaponNameTxt.SetText(weapon.WeaponName);
        weaponRarityTxt.SetText(weapon.WeaponTier.ToString());
        //weaponRarityTxt.color = TierUtility.GetTierColor(weapon.WeaponTier);
        // Level
        weaponIconImg.sprite = weapon.WeaponIcon;
    }
}
