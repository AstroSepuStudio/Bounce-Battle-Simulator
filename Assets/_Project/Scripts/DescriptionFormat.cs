using UnityEngine;

public static class DescriptionFormat
{
    const string ArrowTag = "<sprite name=\"PixelArrowE\">";

    public static string PercentRange(float fromPercent, float toPercent)
    {
        if (Mathf.Approximately(fromPercent, 0f))
            return $"{toPercent:0}%";

        return $"{fromPercent:0}{ArrowTag}{toPercent:0}%";
    }

    public static string LevelRange(int fromLevel, int toLevel)
    {
        if (fromLevel <= 0)
            return $"Unlock";

        return $"Level\n" +
            $"{fromLevel}{ArrowTag}{toLevel}";
    }
}
