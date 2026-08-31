using System;

public class IAPModule
{
    readonly SaveData data;
    readonly Action save;
    readonly CurrencyModule currency;
    readonly WeaponModule weapons;
    readonly WeaponDataSO starterPackWeapon;
    readonly int starterPackGold;
    readonly int monthlySubUpfrontDiamonds;
    readonly int monthlySubDailyDiamonds;
    readonly int monthlySubDurationDays;

    public event Action OnStarterPackClaimed;
    public event Action<bool> OnAdFreeChanged;
    public event Action OnMonthlySubDiamondsClaimed;

    public bool StarterPackClaimed => data.StarterPackClaimed;
    public bool IsAdFreeActive => data.AdFreeActive;
    public bool HasActiveMonthlySub => !string.IsNullOrEmpty(data.MonthlySubExpiryDate) && data.MonthlySubExpiryDate.CompareTo(Today) >= 0;

    string Today => DateTime.UtcNow.ToString("yyyy-MM-dd");

    public IAPModule(SaveData data, Action save, CurrencyModule currency, WeaponModule weapons,
        WeaponDataSO starterPackWeapon, int starterPackGold,
        int monthlySubUpfrontDiamonds, int monthlySubDailyDiamonds, int monthlySubDurationDays)
    {
        this.data = data;
        this.save = save;
        this.currency = currency;
        this.weapons = weapons;
        this.starterPackWeapon = starterPackWeapon;
        this.starterPackGold = starterPackGold;
        this.monthlySubUpfrontDiamonds = monthlySubUpfrontDiamonds;
        this.monthlySubDailyDiamonds = monthlySubDailyDiamonds;
        this.monthlySubDurationDays = monthlySubDurationDays;
    }

    public void GrantDiamondPack(int amount)
    {
        currency.AddDiamonds(amount);
    }

    public void GrantStarterPack()
    {
        if (data.StarterPackClaimed) return;

        data.StarterPackClaimed = true;

        if (starterPackWeapon != null)
            weapons.Add(starterPackWeapon);

        currency.AddGold(starterPackGold);

        OnStarterPackClaimed?.Invoke();
        save();
    }

    public void SetAdFreeActive(bool active)
    {
        if (data.AdFreeActive == active) return;

        data.AdFreeActive = active;
        OnAdFreeChanged?.Invoke(active);
        save();
    }

    public void ActivateMonthlySubscription()
    {
        bool isFreshOrRenewed = !HasActiveMonthlySub;

        DateTime newExpiry = DateTime.UtcNow.AddDays(monthlySubDurationDays);
        data.MonthlySubExpiryDate = newExpiry.ToString("yyyy-MM-dd");

        if (isFreshOrRenewed)
        {
            currency.AddDiamonds(monthlySubUpfrontDiamonds);
            data.MonthlySubLastClaimDate = "";
        }

        TryClaimDailySubscriptionDiamonds();
        save();
    }

    public void TryClaimDailySubscriptionDiamonds()
    {
        if (!HasActiveMonthlySub) return;
        if (data.MonthlySubLastClaimDate == Today) return;

        data.MonthlySubLastClaimDate = Today;
        currency.AddDiamonds(monthlySubDailyDiamonds);

        OnMonthlySubDiamondsClaimed?.Invoke();
        save();
    }

    public void Debug_SimulateNextSubscriptionDay()
    {
        data.MonthlySubLastClaimDate = "";
        TryClaimDailySubscriptionDiamonds();
    }

    public void Debug_ExpireSubscriptionNow()
    {
        data.MonthlySubExpiryDate = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");
        save();
    }
}
