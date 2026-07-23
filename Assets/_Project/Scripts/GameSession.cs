public static class GameSession
{
    public static WeaponDataSO SelectedWeapon { get; private set; }

    public static void SetSelectedWeapon(WeaponDataSO weapon)
    {
        SelectedWeapon = weapon;
    }
}
