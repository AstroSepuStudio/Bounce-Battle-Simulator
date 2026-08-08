using UnityEngine;

public class SpellHudController : MonoBehaviour
{
    [SerializeField] SpellInventory inventory;
    [SerializeField] SpellCard[] cards;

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

        for (int i = 0; i < cards.Length; i++)
        {
            if (i < equipped.Count && equipped[i] != null)
            {
                cards[i].gameObject.SetActive(true);
                cards[i].SetData(equipped[i]);
            }
            else
            {
                cards[i].gameObject.SetActive(false);
            }
        }
    }
}
