using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Zenject;

public class WaveManager : IDisposable, IInitializable
{
    private readonly LevelController _levelController;
    private readonly EnemyCounter _enemyCounter;
    private readonly LevelEventManager _levelEventManager;
    private readonly EnemyPool _enemyPool;

    private Wave _wave;
    private bool _isPlayerDead;
    private bool _isSubscribedToDeadEnemy;
    private bool _isDisposed;

    private int _id;
    private CancellationTokenSource _cancellationTokenSource;

    public WaveManager(LevelController levelController, EnemyCounter enemyCounter, EnemyPool enemyPool,
        LevelEventManager levelEventManager)
    {
        _enemyCounter = enemyCounter;
        _levelController = levelController;
        _enemyPool = enemyPool;
        _levelEventManager = levelEventManager;
    }

    public void Initialize()
    {
        _id = Time.frameCount;

        _levelEventManager.OnDeadPlayer += OnPlayerDead;

        _cancellationTokenSource = new CancellationTokenSource();
    }

    public async UniTask StartWave(Wave wave, CancellationToken token = default)
    {
        if (_isDisposed) return;

        UnsubscribeFromEvents();

        _isSubscribedToDeadEnemy = true;

        _wave = wave;
        _isPlayerDead = false;
        _wave.CurrentAliveEnemies = GetTotalEnemyCount(wave.Enemies);

        _levelEventManager.TriggerStartWave(_wave);

        try
        {
            await SpawnEnemies(token);
        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning("����� �������� �� ������ ������");
        }
        finally
        {
            _levelEventManager.TriggerCancelWave(_wave);
            UnsubscribeFromEvents();
        }
    }

    private async UniTask SpawnEnemies(CancellationToken token)
    {
        _wave.CurrentAliveEnemies = GetTotalEnemyCount(_wave.Enemies);

        foreach (var enemyInfo in _wave.Enemies)
        {
            for (int i = 0; i < enemyInfo.CountEnemy; i++)
            {
                int delay = enemyInfo.SpawnCooldownInMilliseconds;
                while (delay > 0 && !token.IsCancellationRequested)
                {
                    int sleep = Math.Min(delay, 100);
                    await UniTask.Delay(sleep);
                    delay -= sleep;
                }

                if (token.IsCancellationRequested || _isDisposed || !_levelController.IsLevelOpen)
                    return;

                Debug.Log($"Spawned: {_enemyPool.GetObjectByName(enemyInfo.EnemyProfile.Data.Name).name}");
            }
        }
    }

    private int GetTotalEnemyCount(List<WaveEnemy> waveEnemies)
    {
        return waveEnemies.Sum(x => x.CountEnemy);
    }

    private void OnPlayerDead(Player player)
    {
        _isPlayerDead = true;
        UnsubscribeFromEvents();
        _cancellationTokenSource.Cancel();
        _levelEventManager.TriggerCancelWave(_wave);
    }

    private void UnsubscribeFromEvents()
    {
        if (_isSubscribedToDeadEnemy)
        {
            _isSubscribedToDeadEnemy = false;
        }
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        _isDisposed = true;

        UnsubscribeFromEvents();
        _levelEventManager.OnDeadPlayer -= OnPlayerDead;
        _cancellationTokenSource.Cancel();
        _cancellationTokenSource.Dispose();
        _wave = null;
    }
}