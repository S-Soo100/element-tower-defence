using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Enemy : MonoBehaviour
{
    public EnemyData Data { get; private set; }
    public bool IsFlying => Data != null && Data.isFlying;
    public bool IsDead { get; private set; }

    private float _currentHp;
    private float _currentSpeed;
    private Vector2[] _waypoints;
    private int _waypointIndex;
    private Coroutine _slowCoroutine;

    public event Action<Enemy> OnDied;
    public event Action<Enemy> OnReachedBase;

    public void Initialize(EnemyData data, Vector2[] waypoints)
    {
        Data = data;
        _currentHp = data.hp;
        _currentSpeed = data.moveSpeed;
        _waypoints = waypoints;
        _waypointIndex = 1; // Start moving toward waypoint[1] (spawn is waypoint[0])
        transform.position = new Vector3(waypoints[0].x, waypoints[0].y, 0f);
        GetComponent<SpriteRenderer>().sprite = data.sprite;
    }

    private void Update()
    {
        if (IsDead) return;
        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        if (_waypointIndex >= _waypoints.Length) return;

        Vector2 target = _waypoints[_waypointIndex];
        Vector2 current = transform.position;
        Vector2 dir = (target - current).normalized;
        float step = _currentSpeed * Time.deltaTime;

        if (Vector2.Distance(current, target) <= step)
        {
            transform.position = new Vector3(target.x, target.y, 0f);
            _waypointIndex++;

            if (_waypointIndex >= _waypoints.Length)
                ReachBase();
        }
        else
        {
            transform.position = new Vector3(current.x + dir.x * step, current.y + dir.y * step, 0f);
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        _currentHp -= amount;
        if (_currentHp <= 0f)
            Die();
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        if (_slowCoroutine != null) StopCoroutine(_slowCoroutine);
        _slowCoroutine = StartCoroutine(SlowCoroutine(slowPercent, duration));
    }

    private IEnumerator SlowCoroutine(float slowPercent, float duration)
    {
        _currentSpeed = Data.moveSpeed * (1f - slowPercent);
        yield return new WaitForSeconds(duration);
        _currentSpeed = Data.moveSpeed;
        _slowCoroutine = null;
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;
        GameManager.Instance?.AddGold(Data.goldReward);
        OnDied?.Invoke(this);
        Destroy(gameObject);
    }

    private void ReachBase()
    {
        if (IsDead) return;
        IsDead = true;
        GameManager.Instance?.LoseLife(Data.lifeDamage);
        OnReachedBase?.Invoke(this);
        Destroy(gameObject);
    }
}
