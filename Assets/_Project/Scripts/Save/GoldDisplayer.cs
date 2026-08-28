using TMPro;
using UnityEngine;

public class GoldDisplayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI goldTxt;

    private void Start()
    {
        SaveDataManager.Instance.Currency.OnGoldChanged -= UpdateGold;
        SaveDataManager.Instance.Currency.OnGoldChanged += UpdateGold;
        UpdateGold(SaveDataManager.Instance.Currency.Gold);
    }

    private void OnDestroy()
    {
        SaveDataManager.Instance.Currency.OnGoldChanged -= UpdateGold;
    }

    void UpdateGold(int gold)
    {
        goldTxt.text = $"<sprite name=\"coin\">{gold}";
    }

    public void MagicMoneyMaker()
    {
        SaveDataManager.Instance.Currency.AddGold(100);
    }
}
