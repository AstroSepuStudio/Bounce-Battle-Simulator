using System;

public class CurrencyModule
{
    readonly SaveData data;
    readonly Action save;

    public event Action<int> OnGoldChanged;
    public event Action<int> OnDiamondsChanged;
    public event Action<int> OnEssenceChanged;

    public int Gold => data.Gold;
    public int Diamonds => data.Diamonds;
    public int Essence => data.Essence;

    public CurrencyModule(SaveData data, Action save)
    {
        this.data = data;
        this.save = save;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        data.Gold += amount;
        OnGoldChanged?.Invoke(data.Gold);
        save();
    }

    public bool TrySpendGold(int amount)
    {
        if (amount <= 0 || data.Gold < amount) return false;
        data.Gold -= amount;
        OnGoldChanged?.Invoke(data.Gold);
        save();
        return true;
    }

    public void AddDiamonds(int amount)
    {
        if (amount <= 0) return;
        data.Diamonds += amount;
        OnDiamondsChanged?.Invoke(data.Diamonds);
        save();
    }

    public bool TrySpendDiamonds(int amount)
    {
        if (amount <= 0 || data.Diamonds < amount) return false;
        data.Diamonds -= amount;
        OnDiamondsChanged?.Invoke(data.Diamonds);
        save();
        return true;
    }

    public void AddEssence(int amount)
    {
        if (amount <= 0) return;
        data.Essence += amount;
        OnEssenceChanged?.Invoke(data.Essence);
        save();
    }

    public bool TrySpendEssence(int amount)
    {
        if (amount <= 0 || data.Essence < amount) return false;
        data.Essence -= amount;
        OnEssenceChanged?.Invoke(data.Essence);
        save();
        return true;
    }

    internal void ApplyDiamondsDelta(int delta) => data.Diamonds += delta;
    internal void ApplyEssenceDelta(int delta) => data.Essence += delta;
    internal void RaiseDiamondsChanged() => OnDiamondsChanged?.Invoke(data.Diamonds);
    internal void RaiseEssenceChanged() => OnEssenceChanged?.Invoke(data.Essence);
}
