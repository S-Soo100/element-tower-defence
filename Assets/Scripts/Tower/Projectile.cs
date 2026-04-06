using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Enemy _target;
    private float _damage;
    private float _speed = 8f;
    private bool _isAOE;
    private float _aoeRadius;
    private float _slowPercent;
    private float _slowDuration;

    public void Initialize(Enemy target, float damage, bool isAOE, float aoeRadius, float slowPercent, float slowDuration)
    {
        _target = target;
        _damage = damage;
        _isAOE = isAOE;
        _aoeRadius = aoeRadius;
        _slowPercent = slowPercent;
        _slowDuration = slowDuration;
    }

    private void Update()
    {
        if (_target == null || _target.IsDead)
        {
            if (_isAOE)
                ExplodeAOE(transform.position);
            else
                Destroy(gameObject);
            return;
        }

        Vector3 dir = (_target.transform.position - transform.position).normalized;
        float step = _speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, _target.transform.position) <= step)
        {
            OnHit();
        }
        else
        {
            transform.position += dir * step;
        }
    }

    private void OnHit()
    {
        if (_isAOE)
        {
            ExplodeAOE(transform.position);
        }
        else
        {
            if (_target != null && !_target.IsDead)
            {
                _target.TakeDamage(_damage);
                if (_slowPercent > 0f)
                    _target.ApplySlow(_slowPercent, _slowDuration);
            }
            Destroy(gameObject);
        }
    }

    private void ExplodeAOE(Vector3 pos)
    {
        var allEnemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (var e in allEnemies)
        {
            if (!e.IsDead && Vector3.Distance(e.transform.position, pos) <= _aoeRadius)
                e.TakeDamage(_damage);
        }
        Destroy(gameObject);
    }
}
