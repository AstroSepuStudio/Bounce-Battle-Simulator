using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Spell Data", fileName = "Spell")]
public class SpellDataSO : ScriptableObject
{
    public string SpellName = "Spell";
    [TextArea] public string Description;
    public Sprite Icon;
    public Tier Tier = Tier.Copper;
    public int MaxLevel = 10;
    public float BaseCooldown = 20f;
    public SpellSkill SpellPrefab;
    public ItemTag Tags = ItemTag.None;
}
