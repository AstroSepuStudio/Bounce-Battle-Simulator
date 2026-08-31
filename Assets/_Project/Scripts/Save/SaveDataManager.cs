using System;
using System.IO;
using UnityEngine;

public class SaveDataManager : MonoBehaviour
{
    public static SaveDataManager Instance { get; private set; }

    [SerializeField] StoreUpgradeDBSO allUpgrades;
    [SerializeField] WeaponDBSO weaponDB;
    [SerializeField] WeaponDataSO[] defaultUnlockedWeapons;

    [Header("Gacha")]
    [SerializeField] int pullCostDiamonds = 160;
    [SerializeField] int pityThreshold = 100;
    [SerializeField] int copperEssenceValue = 100;
    [SerializeField] int diamondEssenceValue = 300;
    [SerializeField] int cosmicEssenceValue = 600;

    [Header("IAP")]
    [SerializeField] WeaponDataSO starterPackWeapon;
    [SerializeField] int starterPackGold = 5000;
    [SerializeField] int monthlySubUpfrontDiamonds = 300;
    [SerializeField] int monthlySubDailyDiamonds = 60;
    [SerializeField] int monthlySubDurationDays = 30;

    public event Action OnDataLoaded;
    public event Action OnDataSaved;

    SaveData data;

    public CurrencyModule Currency { get; private set; }
    public ExperienceModule Experience { get; private set; }
    public UpgradeModule Upgrades { get; private set; }
    public WeaponModule Weapons { get; private set; }
    public GachaModule Gacha { get; private set; }
    public AdWatchModule AdWatches { get; private set; }
    public IAPModule IAP { get; private set; }

    string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public string SelectedWeapon => data.SelectedWeapon;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public void Load()
    {
        if (File.Exists(SavePath))
        {
            try
            {
                string json = File.ReadAllText(SavePath);
                data = JsonUtility.FromJson<SaveData>(json);
                data ??= new SaveData();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveDataManager] Failed to load save file, using defaults: {e.Message}");
                data = new SaveData();
            }
        }
        else
        {
            data = new SaveData();
        }

        BuildModules();
        OnDataLoaded?.Invoke();
    }

    void BuildModules()
    {
        Currency = new CurrencyModule(data, Save);
        Experience = new ExperienceModule(data, Save);
        Upgrades = new UpgradeModule(data, Save, allUpgrades);
        Weapons = new WeaponModule(data, Save, defaultUnlockedWeapons);
        Gacha = new GachaModule(data, Save, weaponDB, Currency, Weapons,
            pullCostDiamonds, pityThreshold, copperEssenceValue, diamondEssenceValue, cosmicEssenceValue);
        AdWatches = new AdWatchModule(data, Save);
        IAP = new IAPModule(data, Save, Currency, Weapons, starterPackWeapon, starterPackGold,
            monthlySubUpfrontDiamonds, monthlySubDailyDiamonds, monthlySubDurationDays);
    }

    public void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            string tempPath = SavePath + ".tmp";

            File.WriteAllText(tempPath, json);

            if (File.Exists(SavePath))
                File.Delete(SavePath);
            File.Move(tempPath, SavePath);

            OnDataSaved?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveDataManager] Failed to save: {e.Message}");
        }
    }

    public void ChangeSelectedWeapon(string weapon)
    {
        if (weapon == null) return;
        if (data.SelectedWeapon.Equals(weapon)) return;

        data.SelectedWeapon = weapon;
        Save();
    }

    public void ResetSave()
    {
        data = new SaveData();
        BuildModules();
        Save();
        OnDataLoaded?.Invoke();
    }
}
