using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Passive Data", fileName = "Passive")]
public class PassiveDataSO : ScriptableObject, ICostItem
{
    public string PassiveName = "Passive";
    [TextArea(5, 10)] public string Description;
    public Sprite Icon;
    public Tier Tier = Tier.Copper;
    public int PassiveCost = 8;
    public int MaxLevel = 10;
    public PassiveSkill PassivePrefab;
    public ItemTag Tags = ItemTag.None;

    public int Cost => PassiveCost;
}
