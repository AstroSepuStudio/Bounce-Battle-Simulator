using UnityEngine;

[CreateAssetMenu(menuName = "BBS/Enemy Definition", fileName = "Enemy")]
public class EnemyDefinitionSO : ScriptableObject, ICostItem
{
    public string enemyName = "Enemy";
    public GameObject enemyPrefab;
    public int baseCost = 10;

    public int Cost => baseCost;
}
