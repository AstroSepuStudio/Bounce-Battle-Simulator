using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Passive Data", fileName = "Passive")]
public class PassiveDataSO : ScriptableObject, ICostItem
{
    public string passiveName = "Passive";
    [TextArea] public string description;
    public Sprite icon;
    public Tier tier = Tier.Copper;
    public int passiveCost = 8;
    public int maxLevel = 10;
    public PassiveSkill passivePrefab;

    public int Cost => passiveCost;
}
