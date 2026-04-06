using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData _data;
    [SerializeField] private Transform _projectileParent;

    private float _attackTimer;

    public void Initialize(TowerData data, Transform projectileParent)
    {
        _data = data;
        _projectileParent = projectileParent;
        GetComponent<SpriteRenderer>().sprite = data.sprite;
    }

    private void Update()
    {
        if (_data == null) return;
        _attackTimer -= Time.deltaTime;
        if (_attackTimer <= 0f)
        {
            Enemy target = FindTarget();
            if (target != null)
            {
                Attack(target);
                _attackTimer = _data.attackSpeed;
            }
        }
    }

    private Enemy FindTarget()
    {
        var allEnemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        Enemy closest = null;
        float minDist = float.MaxValue;

        foreach (var e in allEnemies)
        {
            if (e.IsDead) continue;
            if (e.IsFlying && !_data.canTargetFlying) continue;

            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist <= _data.range && dist < minDist)
            {
                minDist = dist;
                closest = e;
            }
        }
        return closest;
    }

    private void Attack(Enemy target)
    {
        if (_data.projectilePrefab == null) return;
        Transform parent = _projectileParent != null ? _projectileParent : transform;
        var projGo = Instantiate(_data.projectilePrefab, transform.position, Quaternion.identity, parent);
        var proj = projGo.GetComponent<Projectile>();
        proj?.Initialize(target, _data.damage, _data.isAOE, _data.aoeRadius, _data.slowPercent, _data.slowDuration);
    }

    public bool CanTargetFlying() => _data != null && _data.canTargetFlying;
}
