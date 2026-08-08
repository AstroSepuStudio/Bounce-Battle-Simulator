using System.Collections.Generic;
using UnityEngine;

public class SacrificeResultsPanel : MonoBehaviour
{
    [SerializeField] GameObject root;
    [SerializeField] SacrificeResultEntry[] entries;

    void Awake() => root.SetActive(false);

    public void Show(List<LevelUpResult> results)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            if (i < results.Count)
            {
                entries[i].gameObject.SetActive(true);
                entries[i].SetData(results[i]);
            }
            else
            {
                entries[i].gameObject.SetActive(false);
            }
        }

        root.SetActive(true);
    }

    public void Close() => root.SetActive(false);
}
