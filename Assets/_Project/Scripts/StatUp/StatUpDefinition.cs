using System;
using UnityEngine;

public enum StatUpType { AttackDamage, AttackSpeed, MaxHP, CruiseSpeed, Haste }

[Serializable]
public class StatUpDefinition
{
    public StatUpType type;
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public float percent = 0.1f;
}
