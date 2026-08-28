using TMPro;
using UnityEngine;

public class DiamondDisplayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI diamondTxt;

    private void Start()
    {
        SaveDataManager.Instance.Currency.OnDiamondsChanged -= UpdateDiamonds;
        SaveDataManager.Instance.Currency.OnDiamondsChanged += UpdateDiamonds;
        UpdateDiamonds(SaveDataManager.Instance.Currency.Diamonds);
    }

    private void OnDestroy()
    {
        SaveDataManager.Instance.Currency.OnDiamondsChanged -= UpdateDiamonds;
    }

    void UpdateDiamonds(int diamonds)
    {
        diamondTxt.text = $"<sprite name=\"diamond\">{diamonds}";
    }

    public void MagicDiamondMaker()
    {
        SaveDataManager.Instance.Currency.AddDiamonds(100);
    }
}
