using System;
using System.Collections;
using UnityEngine;

public enum GamePhase { Prepare, Battle, GameOver }

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [SerializeField] private WaveData[] waves;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform enemyParent;

    public int CurrentWave { get; private set; } = 0;
    public GamePhase Phase { get; private set; } = GamePhase.Prepare;

    private int _activeEnemies;
    private bool _spawningDone;

    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveCleared;
    public event Action<Enemy> OnEnemyKilled;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void StartWave()
    {
        if (Phase != GamePhase.Prepare) return;
        if (CurrentWave >= waves.Length) return;
        if (GameManager.Instance.IsGameEnded()) return;

        Phase = GamePhase.Battle;
        _activeEnemies = 0;
        _spawningDone = false;
        OnWaveStarted?.Invoke(CurrentWave + 1);
        StartCoroutine(SpawnCoroutine(waves[CurrentWave]));
    }

    private IEnumerator SpawnCoroutine(WaveData data)
    {
        var waypoints = GridManager.Instance.GetWaypoints();

        foreach (var entry in data.spawnEntries)
        {
            if (GameManager.Instance.IsGameEnded()) yield break;

            if (entry.enemyData == null)
            {
                yield return new WaitForSeconds(entry.waitTime);
                continue;
            }

            for (int i = 0; i < entry.count; i++)
            {
                if (GameManager.Instance.IsGameEnded()) yield break;
                SpawnEnemy(entry.enemyData, waypoints);
                if (i < entry.count - 1)
                    yield return new WaitForSeconds(entry.interval);
            }
        }

        _spawningDone = true;
        CheckWaveCleared(); // In case all enemies already died during spawning
    }

    private void SpawnEnemy(EnemyData data, Vector2[] waypoints)
    {
        var go = Instantiate(enemyPrefab, enemyParent);
        var enemy = go.GetComponent<Enemy>();
        enemy.Initialize(data, waypoints);
        enemy.OnDied += HandleEnemyDied;
        enemy.OnReachedBase += HandleEnemyReachedBase;
        _activeEnemies++;
    }

    private void HandleEnemyDied(Enemy enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        enemy.OnReachedBase -= HandleEnemyReachedBase;
        _activeEnemies--;
        OnEnemyKilled?.Invoke(enemy);
        CheckWaveCleared();
    }

    private void HandleEnemyReachedBase(Enemy enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        enemy.OnReachedBase -= HandleEnemyReachedBase;
        _activeEnemies--;
        CheckWaveCleared();
    }

    private void CheckWaveCleared()
    {
        if (GameManager.Instance.IsGameEnded()) return;
        if (!_spawningDone) return;
        if (_activeEnemies > 0) return;

        int waveBonus = waves[CurrentWave].bonusGold;
        if (waveBonus > 0)
            GameManager.Instance.AddGold(waveBonus);

        int clearedWaveNum = CurrentWave + 1;
        CurrentWave++;

        if (CurrentWave >= waves.Length)
        {
            GameManager.Instance.TriggerVictory();
        }
        else
        {
            Phase = GamePhase.Prepare;
            OnWaveCleared?.Invoke(clearedWaveNum);
        }
    }
}
