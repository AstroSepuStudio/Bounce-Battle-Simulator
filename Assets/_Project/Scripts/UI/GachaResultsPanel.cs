using System.Collections.Generic;
using UnityEngine;

public class GachaResultsPanel : MonoBehaviour
{
    [SerializeField] MainMenuManager mainMenuManager;
    [SerializeField] GameObject panelRoot;
    [SerializeField] Transform resultsContainer;
    [SerializeField] GachaResultSlot[] resultSlots;

    private void Start()
    {
        panelRoot.SetActive(false);
    }

    public void Show(List<GachaPullResult> results)
    {
        int q = results.Count;
        for (int i = 0; i < resultSlots.Length; i++)
        {
            if (i < q)
            {
                resultSlots[i].gameObject.SetActive(true);
                resultSlots[i].SetData(results[i]);
            }
            else resultSlots[i].gameObject.SetActive(false);
        }

        panelRoot.SetActive(true);
        mainMenuManager.SetInteractableConstantButtons(false);
    }

    public void Close()
    {
        mainMenuManager.SetInteractableConstantButtons(true);
        panelRoot.SetActive(false);
    }
}
