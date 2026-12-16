using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;


public class OffScreenIndicatorSystem : IDisposable, ILateTickable
{
    private readonly Camera _camera;
    private readonly EnemyPointerPool _enemyPointerPool;
    private readonly GlobalEventManager _globalEventManager;
    private readonly SpawnUnitEventManager _spawnUnitEventManager;
    private readonly Dictionary<Enemy, Transform> _activeIndicators = new Dictionary<Enemy, Transform>();
    private  Player _player;
    private const float Radius = 2.5f;

    public OffScreenIndicatorSystem(Camera camera, EnemyPointerPool enemyPointerPool, GlobalEventManager globalEventManager,
        SpawnUnitEventManager spawnUnitEventManager)
    {
        Debug.LogError("OffScreenIndicatorSystem");
        _camera = camera;
        _enemyPointerPool = enemyPointerPool;
        _globalEventManager = globalEventManager;
        _spawnUnitEventManager = spawnUnitEventManager;

        _globalEventManager.OnDeadEnemy += UnregisterEnemy;
        _spawnUnitEventManager.OnEnemySpawn += RegisterEnemy;
        _spawnUnitEventManager.OnPlayerSpawn += InitializePlayer;
    }

    public void Dispose()
    {
        _spawnUnitEventManager.OnEnemySpawn -= RegisterEnemy;
        _globalEventManager.OnDeadEnemy -= UnregisterEnemy;
        _spawnUnitEventManager.OnPlayerSpawn -= InitializePlayer;

    }

    private void InitializePlayer(Player player)
    {
        _player = player;
    }

    private void RegisterEnemy(Enemy enemy)
    {
        if (enemy == null || _activeIndicators.ContainsKey(enemy)) return;

        GameObject pointer = _enemyPointerPool.GetObject();
        if (pointer != null)
        {
            pointer.SetActive(false);
            _activeIndicators.Add(enemy, pointer.transform);
        }
    }

    private void UnregisterEnemy(Enemy enemy)
    {
        if (enemy == null) return;

        if (_activeIndicators.TryGetValue(enemy, out Transform pointerTransform))
        {
            _enemyPointerPool.ReturnObject(pointerTransform.gameObject);
            _activeIndicators.Remove(enemy);
        }
    }

    public void LateTick()
    {
        Debug.LogError(1);

        if (_player == null) return;
        
        Debug.LogError(2);

        Vector2 playerPos = _player.transform.position;

        foreach (var pair in _activeIndicators)
        {
            Enemy enemy = pair.Key;
            Transform pointer = pair.Value;

            Debug.LogError(3);

            if (enemy == null || !enemy.gameObject.activeInHierarchy)
            {
                pointer.gameObject.SetActive(false);
                continue;
            }

            Debug.LogError(4);


            Vector3 viewportPos = _camera.WorldToViewportPoint(enemy.transform.position);
            bool isOffScreen = viewportPos.x < 0f || viewportPos.x > 1f ||
                               viewportPos.y < 0f || viewportPos.y > 1f;

            pointer.gameObject.SetActive(isOffScreen);

            if (isOffScreen)
            {
                Vector2 direction = ((Vector2)enemy.transform.position - playerPos).normalized;

                pointer.position = playerPos + direction * Radius;

                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                pointer.rotation = Quaternion.Euler(0f, 0f, angle + 90f);
            }

            Debug.LogError(5);
        }
    }
}

