using TMPro;
using UnityEngine;

public class LevelXPDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelTxt;
    [SerializeField] TextMeshProUGUI xpTxt;

    void OnEnable()
    {
        SaveDataManager.Instance.Experience.OnExperienceChanged += HandleExperienceChanged;
        SaveDataManager.Instance.Experience.OnLevelUp += HandleLevelUp;

        Refresh();
    }

    void OnDisable()
    {
        if (SaveDataManager.Instance == null) return;

        SaveDataManager.Instance.Experience.OnExperienceChanged -= HandleExperienceChanged;
        SaveDataManager.Instance.Experience.OnLevelUp -= HandleLevelUp;
    }

    void Refresh()
    {
        int level = SaveDataManager.Instance.Experience.Level;
        float currentXP = SaveDataManager.Instance.Experience.CurrentXP;
        float requiredXP = SaveDataManager.Instance.Experience.RequiredXPForLevel(level + 1);

        SetLevelText(level);
        SetXPText(currentXP, requiredXP);
    }

    void HandleExperienceChanged(int level, float currentXP, float requiredXP)
    {
        SetLevelText(level);
        SetXPText(currentXP, requiredXP);
    }

    void HandleLevelUp(int newLevel)
    {
        SetLevelText(newLevel);
    }

    void SetLevelText(int level)
    {
        if (levelTxt != null)
            levelTxt.SetText($"Lv. {level}");
    }

    void SetXPText(float currentXP, float requiredXP)
    {
        if (xpTxt != null)
            xpTxt.SetText($"{Mathf.FloorToInt(currentXP)} / {Mathf.CeilToInt(requiredXP)} XP");
    }
}
