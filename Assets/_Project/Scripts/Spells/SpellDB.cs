using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Spell Database", fileName = "SpellDB")]
public class SpellDB : ScriptableObject
{
    public SpellDataSO[] AvailableSpells;
}
