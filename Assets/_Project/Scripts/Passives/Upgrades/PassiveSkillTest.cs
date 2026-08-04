using UnityEngine;

public class PassiveSkillTest : PassiveSkill
{
    protected override void OnEquip(int level)
    {
        Debug.Log($"[{gameObject.name}] Passive has been successfully applied with a level of Lv.{level}", this);
    }

    protected override void OnLevelUp(int previousLevel, int newLevel)
    {
        Debug.Log($"[{gameObject.name}] Passive has leveled up from Lv.{previousLevel} to Lv.{newLevel}", this);
    }

    public override void OnRemove()
    {
        Debug.Log($"[{gameObject.name}] Passive has been successfully removed", this);
    }

    public override string BuildDescription(int fromLevel, int toLevel)
    {
        return "This is a test passive";
    }
}
