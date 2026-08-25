using TMPro;
using UnityEngine;

public class LevelXPDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelTxt;
    [SerializeField] TextMeshProUGUI xpTxt;

    void OnEnable()
    {
        SaveDataManager.Instance.OnExperienceChanged += HandleExperienceChanged;
        SaveDataManager.Instance.OnLevelUp += HandleLevelUp;

        Refresh();
    }

    void OnDisable()
    {
        if (SaveDataManager.Instance == null) return;

        SaveDataManager.Instance.OnExperienceChanged -= HandleExperienceChanged;
        SaveDataManager.Instance.OnLevelUp -= HandleLevelUp;
    }

    void Refresh()
    {
        int level = SaveDataManager.Instance.Level;
        float currentXP = SaveDataManager.Instance.CurrentXP;
        float requiredXP = SaveDataManager.Instance.RequiredXPForLevel(level + 1);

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
