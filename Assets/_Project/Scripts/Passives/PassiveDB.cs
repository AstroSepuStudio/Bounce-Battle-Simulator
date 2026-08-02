using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Passive Database", fileName = "PassiveDB")]
public class PassiveDB : ScriptableObject
{
    public PassiveDataSO[] AvailablePassives;
}
