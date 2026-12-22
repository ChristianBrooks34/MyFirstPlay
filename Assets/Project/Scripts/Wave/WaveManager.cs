using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Zenject;

public class WaveManager : IDisposable, IInitializable
{
    private readonly LevelEventManager _levelEventManager;
    private readonly EnemyPool _enemyPool;

    private Wave _wave;
    private bool _isSubscribedToDeadEnemy;
    private bool _isDisposed;
    private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

    public WaveManager(EnemyPool enemyPool, LevelEventManager levelEventManager)
    {
        _enemyPool = enemyPool;
        _levelEventManager = levelEventManager;
    }

    public void Initialize()
    {
        _levelEventManager.OnDeadPlayer += OnPlayerDead;
    }

    public async UniTask StartWave(Wave wave, CancellationToken token = default)
    {
        if (_isDisposed) return;

        UnsubscribeFromEvents();

        _isSubscribedToDeadEnemy = true;

        _wave = wave;
        _wave.CurrentAliveEnemies = GetTotalEnemyCount(wave.Enemies);

        _levelEventManager.TriggerStartWave(_wave);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, _cancellationTokenSource.Token);

        try
        {
            await SpawnEnemies(linkedCts.Token);
        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning("Wave was canceled during enemy spawning.");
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
                    await UniTask.Delay(sleep, cancellationToken: token);
                    delay -= sleep;
                }

                if (token.IsCancellationRequested || _isDisposed)
                    return;

                _enemyPool.GetObjectByName(enemyInfo.EnemyProfile.GetBaseData().Name);
            }
        }
    }

    private int GetTotalEnemyCount(List<WaveEnemy> waveEnemies)
    {
        return waveEnemies.Sum(x => x.CountEnemy);
    }

    private void OnPlayerDead(Player player)
    {
        UnsubscribeFromEvents();
        _cancellationTokenSource?.Cancel();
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
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _wave = null;
    }
}