using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Stat Up Database", fileName = "StatUpDB")]
public class StatUpDB : ScriptableObject
{
    public StatUpDefinition[] definitions;
    public Tier tier = Tier.Copper;
}
