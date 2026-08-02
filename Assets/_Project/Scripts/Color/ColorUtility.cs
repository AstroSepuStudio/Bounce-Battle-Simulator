using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class ColorUtility : MonoBehaviour
{
    [SerializeField] TierColorDataSO colorData;

    static Dictionary<Tier, Color> colorsByTier;
    static Color fallbackColor = Color.gray;
    static bool isInitialized;

    void Awake()
    {
        Initialize(colorData);
    }

    public static void Initialize(TierColorDataSO data)
    {
        colorsByTier = new Dictionary<Tier, Color>();

        if (data == null)
        {
            Debug.LogWarning("No TierColorDataSO assigned.");
            isInitialized = true;
            return;
        }

        fallbackColor = data.fallbackColor;

        foreach (var entry in data.entries)
            colorsByTier[entry.tier] = entry.color;

        isInitialized = true;
    }

    public static Color GetColor(Tier tier)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("GetColor called before initialization");
            return fallbackColor;
        }

        return colorsByTier.TryGetValue(tier, out var color) ? color : fallbackColor;
    }
}
