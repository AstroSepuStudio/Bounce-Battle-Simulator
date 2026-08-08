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

    public static string ValueRange(float fromValue, float toValue, string suffix = "")
    {
        if (Mathf.Approximately(fromValue, 0f))
            return $"{toValue:0.#}{suffix}";
        return $"{fromValue:0.#}{suffix}{ArrowTag}{toValue:0.#}{suffix}";
    }

    public static string LevelRange(int fromLevel, int toLevel)
    {
        if (fromLevel <= 0)
            return $"Unlock";

        return $"Level\n" +
            $"{fromLevel}{ArrowTag}{toLevel}";
    }
}
