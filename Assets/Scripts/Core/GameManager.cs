using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Starting Values")]
    [SerializeField] private int startingGold = 100;
    [SerializeField] private int startingLives = 10;

    public int Gold { get; private set; }
    public int Lives { get; private set; }

    public event Action<int> OnGoldChanged;
    public event Action<int> OnLivesChanged;
    public event Action OnGameOver;
    public event Action OnVictory;

    private bool _gameEnded = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Gold = startingGold;
        Lives = startingLives;
        OnGoldChanged?.Invoke(Gold);
        OnLivesChanged?.Invoke(Lives);
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        OnGoldChanged?.Invoke(Gold);
    }

    public bool SpendGold(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        OnGoldChanged?.Invoke(Gold);
        return true;
    }

    public void LoseLife(int amount)
    {
        if (_gameEnded) return;
        Lives -= amount;
        Lives = Mathf.Max(0, Lives);
        OnLivesChanged?.Invoke(Lives);
        if (Lives <= 0)
            TriggerGameOver();
    }

    private void TriggerGameOver()
    {
        if (_gameEnded) return;
        _gameEnded = true;
        OnGameOver?.Invoke();
    }

    public void TriggerVictory()
    {
        if (_gameEnded) return;
        _gameEnded = true;
        OnVictory?.Invoke();
    }

    public bool IsGameEnded() => _gameEnded;
}
