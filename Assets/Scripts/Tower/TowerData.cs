using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "TowerDefense/TowerData")]
public class TowerData : ScriptableObject
{
    public string towerName;
    public int cost;
    public float damage;
    public float attackSpeed;   // seconds per attack
    public float range;         // in tiles
    public bool isAOE;
    public float aoeRadius;
    public bool canTargetFlying;
    public float slowPercent;
    public float slowDuration;
    public Sprite sprite;
    public GameObject projectilePrefab;
}
