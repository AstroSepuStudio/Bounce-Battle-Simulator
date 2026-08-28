using TMPro;
using UnityEngine;

public class PityDisplayer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI pityTxt;

    private void Start()
    {
        SaveDataManager.Instance.Gacha.OnPityChanged -= UpdatePity;
        SaveDataManager.Instance.Gacha.OnPityChanged += UpdatePity;
        UpdatePity(SaveDataManager.Instance.Gacha.Pity);
    }

    private void OnDestroy()
    {
        SaveDataManager.Instance.Gacha.OnPityChanged -= UpdatePity;
    }

    void UpdatePity(int pity)
    {
        pityTxt.text = $"{pity} / {SaveDataManager.Instance.Gacha.PityThreshold}";
    }
}
