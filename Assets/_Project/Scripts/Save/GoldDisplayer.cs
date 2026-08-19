using TMPro;
using UnityEngine;

public class GoldDisplayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI goldTxt;

    private void Start()
    {
        SaveDataManager.Instance.OnGoldChanged -= UpdateGold;
        SaveDataManager.Instance.OnGoldChanged += UpdateGold;
        UpdateGold(SaveDataManager.Instance.Gold);
    }

    private void OnDestroy()
    {
        SaveDataManager.Instance.OnGoldChanged -= UpdateGold;
    }

    void UpdateGold(int gold)
    {
        goldTxt.text = gold.ToString();
    }

    public void MagicMoneyMaker()
    {
        SaveDataManager.Instance.AddGold(100);
    }
}
