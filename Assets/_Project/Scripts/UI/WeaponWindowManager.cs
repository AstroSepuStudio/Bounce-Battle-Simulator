using UnityEngine;
using UnityEngine.Events;

public class WeaponWindowManager : MonoBehaviour
{
    [SerializeField] MainMenuManager menuWS;
    [SerializeField] UIWindow weaponDetailWindow;
 
    [SerializeField] WeaponWindowSlot[] slots;
    [SerializeField] WeaponDataSO[] weaponDatas;

    WeaponWindowSlot currentSelection;

    public UnityEvent<WeaponDataSO> OnSelectedWeaponChange = new();

    private void Start()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (weaponDatas.Length <= i)
            {
                slots[i].HideSlot();
                continue;
            }

            slots[i].DisplayWeapon(weaponDatas[i]);
            slots[i].WWManager = this;
        }

        int savedIndex = GetWeaponIndex(SaveDataManager.Instance.SelectedWeapon);
        WeaponWindowSlot initialSlot = slots[savedIndex];

        if (initialSlot.IsLocked)
        {
            WeaponWindowSlot fallback = FindFirstUnlockedSlot();
            if (fallback != null)
                initialSlot = fallback;
        }

        SelectSlot(slots[GetWeaponIndex(SaveDataManager.Instance.SelectedWeapon)], false);
    }

    void OnEnable()
    {
        if (SaveDataManager.Instance != null)
            SaveDataManager.Instance.Weapons.OnWeaponsChanged += HandleWeaponsChanged;
    }

    void OnDisable()
    {
        if (SaveDataManager.Instance != null)
            SaveDataManager.Instance.Weapons.OnWeaponsChanged -= HandleWeaponsChanged;
    }

    void HandleWeaponsChanged()
    {
        foreach (var slot in slots)
            if (slot.Weapon != null)
                slot.RefreshLockAndLevel();
    }

    WeaponWindowSlot FindFirstUnlockedSlot()
    {
        foreach (var slot in slots)
            if (slot.Weapon != null && !slot.IsLocked)
                return slot;
        return null;
    }

    public void SelectSlot(WeaponWindowSlot slot) => SelectSlot(slot, true);

    public void SelectSlot(WeaponWindowSlot slot, bool save = true)
    {
        if (slot.IsLocked) return;

        if (currentSelection != null)
            currentSelection.DeselectSlot();

        slot.SelectSlot();
        currentSelection = slot;
        OnSelectedWeaponChange?.Invoke(slot.Weapon);

        if (save)
            SaveDataManager.Instance.ChangeSelectedWeapon(slot.Weapon.WeaponName);
    }

    public void OpenWeaponDetails(WeaponDataSO weapon)
    {
        Debug.Log($"*Displays {weapon.WeaponName} details*");
        menuWS.OpenWindow(weaponDetailWindow);
    }

    private int GetWeaponIndex(string weapon)
    {
        for (int i = 0; i < weaponDatas.Length; i++)
        {
            if (weaponDatas[i].WeaponName.Equals(weapon))
                return i;
        }

        return 0;
    }

#if UNITY_EDITOR
    [ContextMenu("Scan Weapon Slots")]
    void ScanWeaponSlots()
    {
        slots = GetComponentsInChildren<WeaponWindowSlot>(includeInactive: true);
        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"Found {slots.Length} weapon slots.", this);
    }
#endif
}
