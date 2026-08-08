using UnityEngine;
using UnityEngine.Events;

public class WeaponWindowManager : MonoBehaviour
{
    [SerializeField] MainMenuManager menuWS;
    [SerializeField] RectTransform weaponDetailWindow;
 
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

        SelectSlot(slots[0]);
    }

    public void SelectSlot(WeaponWindowSlot slot)
    {
        if (currentSelection != null)
            currentSelection.DeselectSlot();

        slot.SelectSlot();
        currentSelection = slot;

        OnSelectedWeaponChange?.Invoke(slot.Weapon);
    }

    public void OpenWeaponDetails(WeaponDataSO weapon)
    {
        Debug.Log($"*Displays {weapon.WeaponName} details*");
        menuWS.OpenWindow(weaponDetailWindow);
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
