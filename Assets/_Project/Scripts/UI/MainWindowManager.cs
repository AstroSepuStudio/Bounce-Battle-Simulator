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
        weaponNameTxt.SetText(weapon.weaponName);
        weaponRarityTxt.SetText(weapon.weaponTier.ToString());
        weaponRarityTxt.color = TierUtility.GetTierColor(weapon.weaponTier);
        // Level
        weaponIconImg.sprite = weapon.weaponIcon;
    }
}
