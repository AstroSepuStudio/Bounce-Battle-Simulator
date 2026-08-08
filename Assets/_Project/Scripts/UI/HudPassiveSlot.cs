using UnityEngine;
using UnityEngine.UI;

public class HudPassiveSlot : MonoBehaviour
{
    [SerializeField] Image iconImg;
    [SerializeField] Image borderImg;

    PassiveHudController controller;
    PassiveSkill boundSkill;

    public bool IsEmpty => boundSkill == null;

    public void SetUp(PassiveHudController controller)
    {
        this.controller = controller;
        iconImg.enabled = false;
        borderImg.color = Color.white;
    }

    public void OpenDetails() => controller.OpenDetails(boundSkill);

    public void SetData(PassiveSkill skill)
    {
        boundSkill = skill;
        iconImg.enabled = true;
        iconImg.sprite = skill.Data.Icon;

        Color tierColor = ColorUtility.GetColor(skill.Data.Tier);
        borderImg.color = tierColor;
    }

    public void Clear()
    {
        boundSkill = null;
        iconImg.enabled = false;
        borderImg.color = Color.white;
    }
}
