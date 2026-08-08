using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DetailsPanel : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] Image iconImg;
    [SerializeField] Image borderImg;
    [SerializeField] TextMeshProUGUI nameTxt;
    [SerializeField] TextMeshProUGUI descriptionTxt;
    [SerializeField] TextMeshProUGUI levelTxt;

    public event Action OnShow;
    public event Action OnHidden;

    public readonly struct DetailInfo
    {
        public readonly Sprite Icon;
        public readonly string Name;
        public readonly string Description;
        public readonly Tier Tier;
        public readonly int Level;

        public DetailInfo(Sprite icon, string name, string description, Tier tier, int level)
        {
            Icon = icon;
            Name = name;
            Description = description;
            Tier = tier;
            Level = level;
        }
    }

    void Awake()
    {
        root.SetActive(false);
    }

    public void Show(DetailInfo info)
    {
        iconImg.sprite = info.Icon;
        nameTxt.text = info.Name;
        descriptionTxt.text = info.Description;
        levelTxt.text = $"Level\n{info.Level}";

        Color tierColor = ColorUtility.GetColor(info.Tier);
        nameTxt.color = tierColor;
        borderImg.color = tierColor;

        root.SetActive(true);
        OnShow?.Invoke();
    }

    public void Hide()
    {
        root.SetActive(false);
        OnHidden?.Invoke();
    }
}
