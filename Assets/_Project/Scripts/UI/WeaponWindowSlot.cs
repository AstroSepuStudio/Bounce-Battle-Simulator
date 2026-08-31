using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponWindowSlot : MonoBehaviour
{
    public WeaponWindowManager WWManager;

    [Header("References")]
    [SerializeField] TextMeshProUGUI weaponNameTxt;
    [SerializeField] TextMeshProUGUI weaponLvlTxt;
    [SerializeField] TextMeshProUGUI weaponTierTxt;
    [SerializeField] Image weaponIconImg;
    [SerializeField] Image borderImg;
    [SerializeField] WeaponDataSO weapon;
    [SerializeField] GameObject lockOverlay;

    [Header("Selection options")]
    [SerializeField] float rotation = 3;
    [SerializeField] Vector3 scale = new(1.1f, 1.1f, 1);

    public WeaponDataSO Weapon => weapon;
    public bool IsLocked { get; private set; }

    public void DisplayWeapon(WeaponDataSO weapon)
    {
        this.weapon = weapon;
        gameObject.SetActive(true);

        weaponNameTxt.SetText(weapon.WeaponName);
        weaponTierTxt.SetText(weapon.WeaponTier.ToString());
        weaponIconImg.sprite = weapon.WeaponIcon;

        RefreshLockAndLevel();
    }

    public void RefreshLockAndLevel()
    {
        if (weapon == null) return;

        IsLocked = !SaveDataManager.Instance.Weapons.IsUnlocked(weapon);

        if (lockOverlay != null)
            lockOverlay.SetActive(IsLocked);

        weaponIconImg.color = IsLocked ? Color.gray : Color.white;

        if (IsLocked)
            weaponLvlTxt.SetText("Locked");
        else
            weaponLvlTxt.SetText($"Lv. {SaveDataManager.Instance.Weapons.GetLevel(weapon)}");
    }

    public void HideSlot()
    {
        gameObject.SetActive(false);
    }

    public void TrySelectSlot()
    {
        if (IsLocked)
        {
            MessageWindowManager.Instance.Show("Weapon Locked", $"Pull {weapon.WeaponName} from the gacha to unlock it.");
            return;
        }

        WWManager.SelectSlot(this);
    }

    public void DisplayDetails()
    {
        WWManager.OpenWeaponDetails(weapon);
    }

    public void SelectSlot()
    {
        GameSession.SetSelectedWeapon(weapon);

        borderImg.rectTransform.localRotation = Quaternion.Euler(0, 0, rotation);
        borderImg.color = TierUtility.GetTierColor(weapon.WeaponTier);
        borderImg.rectTransform.localScale = scale;
    }

    public void DeselectSlot()
    {
        borderImg.rectTransform.localRotation = Quaternion.identity;
        borderImg.color = Color.white;
        borderImg.rectTransform.localScale = Vector3.one;
    }
}
