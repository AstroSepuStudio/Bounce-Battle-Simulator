using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int Version = 1;
    public int Gold;
    public int Diamonds;
    public int Essence;
    public int PullPityCounter;
    public int Level = 1;
    public string SelectedWeapon = "";
    public float CurrentXP;
    public List<UpgradeLevelEntry> UpgradeLevels = new();
    public List<WeaponLevelEntry> WeaponLevels = new();
    public List<AdWatchEntry> AdWatchCounts = new();

    public bool StarterPackClaimed;
    public bool AdFreeActive;
    public string MonthlySubExpiryDate = "";
    public string MonthlySubLastClaimDate = "";
}

[Serializable]
public class UpgradeLevelEntry
{
    public string UpgradeID;
    public int Level;
}

[Serializable]
public class WeaponLevelEntry
{
    public string WeaponID;
    public int Level;
}

[Serializable]
public class AdWatchEntry
{
    public string Key;
    public int Count;
    public string Date;
}
