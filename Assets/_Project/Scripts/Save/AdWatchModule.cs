using System;

public class AdWatchModule
{
    public readonly int DailyDiamondCap = 3;

    readonly SaveData data;
    readonly Action save;

    public event Action<string, int> OnWatchCountChanged;

    public AdWatchModule(SaveData data, Action save)
    {
        this.data = data;
        this.save = save;
    }

    string Today => DateTime.UtcNow.ToString("yyyy-MM-dd");

    public int GetWatchesToday(string key)
    {
        var entry = FindEntry(key);
        if (entry == null) return 0;

        if (entry.Date != Today)
            return 0;

        return entry.Count;
    }

    public int WatchesCap(string key)
    {
        var entry = FindEntry(key);
        if (entry == null) return 0;

        if (key.Equals(RewardedAdManager.DiamondID))
            return 3;
        else if (key.Equals(RewardedAdManager.FreePullID))
            return 1;

        return 0;
    }

    public bool CanWatch(string key)
    {
        return GetWatchesToday(key) < WatchesCap(key);
    }

    public void RecordWatch(string key)
    {
        if (string.IsNullOrEmpty(key)) return;

        var entry = FindEntry(key);
        if (entry == null)
        {
            entry = new AdWatchEntry { Key = key, Count = 0, Date = Today };
            data.AdWatchCounts.Add(entry);
        }
        else if (entry.Date != Today)
        {
            entry.Date = Today;
            entry.Count = 0;
        }

        entry.Count++;
        OnWatchCountChanged?.Invoke(key, entry.Count);
        save();
    }

    AdWatchEntry FindEntry(string key)
    {
        foreach (var e in data.AdWatchCounts)
            if (e.Key == key)
                return e;
        return null;
    }

    public void Debug_ResetWatchesToday(string key)
    {
        var entry = FindEntry(key);
        if (entry == null) return;

        entry.Count = 0;
        entry.Date = Today;
        OnWatchCountChanged?.Invoke(key, 0);
        save();
    }
}
