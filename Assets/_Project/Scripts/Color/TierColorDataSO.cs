using System;
using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Tier Color Data", fileName = "TierColors")]
public class TierColorDataSO : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public Tier tier;
        public Color color = Color.white;
    }

    public Entry[] entries;
    public Color fallbackColor = Color.gray;
}
