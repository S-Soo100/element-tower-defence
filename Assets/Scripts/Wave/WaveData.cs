using System;
using UnityEngine;

[Serializable]
public class SpawnEntry
{
    public EnemyData enemyData;  // null = wait
    public int count;
    public float interval;
    public float waitTime;       // used when enemyData is null
}

[CreateAssetMenu(fileName = "WaveData", menuName = "TowerDefense/WaveData")]
public class WaveData : ScriptableObject
{
    public SpawnEntry[] spawnEntries;
    public int bonusGold;
}
