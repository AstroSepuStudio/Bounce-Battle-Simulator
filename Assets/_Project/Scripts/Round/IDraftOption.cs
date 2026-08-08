using UnityEngine;

public interface IDraftOption
{
    Sprite Icon { get; }
    string DisplayName { get; }
    string Description { get; }
    Tier Tier { get; }
    int CurrentLevel { get; }
    int NextLevel { get; }
    bool ConsumesRound { get; }
    void Select();
}
