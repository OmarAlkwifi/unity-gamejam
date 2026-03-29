using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    [Header("Settings")]
    public bool startTimerOnPlay = true;

    HashSet<EnemyHealth> _aliveEnemies = new HashSet<EnemyHealth>();
    bool _gameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (startTimerOnPlay && GameTimer.Instance != null)
            GameTimer.Instance.StartTimer();
    }

    public void RegisterEnemy(EnemyHealth enemy)
    {
        _aliveEnemies.Add(enemy);
        _gameOver = false;
    }

    public void EnemyDied(EnemyHealth enemy)
    {
        _aliveEnemies.Remove(enemy);
        Debug.Log($"Enemy down! {_aliveEnemies.Count} remaining.");

        if (_aliveEnemies.Count == 0 && !_gameOver)
        {
            _gameOver = true;
            if (GameTimer.Instance != null)
                GameTimer.Instance.StopTimer();

            Debug.Log("All enemies cleared!");
        }
    }

    public int AliveCount => _aliveEnemies.Count;
}