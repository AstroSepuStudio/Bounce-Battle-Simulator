using System;
using UnityEngine;

public class TriangleOptionDraftOption : IDraftOption
{
    readonly string optionName;
    readonly string description;
    readonly Sprite icon;
    readonly Action onSelect;

    public Sprite Icon => icon;
    public string DisplayName => optionName;
    public string Description => description;
    public Tier Tier => Tier.Copper;
    public int CurrentLevel => 0;
    public int NextLevel => 0;
    public bool ConsumesRound => false;

    public TriangleOptionDraftOption(string optionName, string description, Action onSelect, Sprite icon = null)
    {
        this.optionName = optionName;
        this.description = description;
        this.onSelect = onSelect;
        this.icon = icon;
    }

    public void Select() => onSelect?.Invoke();
}
