using UnityEngine;
using static DetailsPanel;

public class PassiveHudController : MonoBehaviour
{
    [SerializeField] PassiveInventory inventory;
    [SerializeField] HudPassiveSlot[] slots;
    [SerializeField] DetailsPanel detailsPanel;

    void Awake()
    {
        foreach (var slot in slots)
            slot.SetUp(this);
    }

    void OnEnable()
    {
        inventory.OnEquippedChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        inventory.OnEquippedChanged -= Refresh;
    }

    void Refresh()
    {
        var equipped = inventory.Equipped;

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < equipped.Count && equipped[i] != null)
                slots[i].SetData(equipped[i]);
            else
                slots[i].Clear();
        }
    }

    public void OpenDetails(PassiveSkill skill)
    {
        var info = new DetailInfo(
            skill.Data.Icon,
            skill.Data.PassiveName,
            skill.BuildDescription(0, skill.CurrentLevel),
            skill.Data.Tier,
            skill.CurrentLevel);

        detailsPanel.Show(info);
    }
}
