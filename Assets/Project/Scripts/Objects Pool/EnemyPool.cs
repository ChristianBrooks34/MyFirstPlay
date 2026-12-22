using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyPool : IObjectPool, IDisposable
{
    private readonly SpawnUnitEventManager _spawnUnitEventManager;
    private readonly LevelController _levelController;
    private readonly Game _game;
    private readonly SpawnPositionResolver _spawnPositionResolver;
    private Dictionary<string, Queue<Enemy>> _poolByName = new Dictionary<string, Queue<Enemy>>();
    private HashSet<Enemy> _activeObjects = new HashSet<Enemy>();
    private Vector3 _spawnPosition;

    public EnemyPool(LevelController levelController, Game game, SpawnUnitEventManager spawnUnitEventManager,
        SpawnPositionResolver spawnPositionResolver)
    {
        _game = game;
        _levelController = levelController;
        _spawnUnitEventManager = spawnUnitEventManager;
        _spawnPositionResolver = spawnPositionResolver;

        _spawnUnitEventManager.OnPlayerSpawn += SpawnGameObjects;
    }

    public void GetAllActiveObjects(List<GameObject> result)
    {
        result.Clear();
        
        foreach (var enemy in _activeObjects)
        {
            if (enemy != null)
                result.Add(enemy.gameObject);
        }
    }

    public GameObject GetObject()
    {
        foreach (var queue in _poolByName.Values)
        {
            if (queue.Count > 0)
            {
                var enemy = queue.Dequeue();
                if (enemy == null || enemy.gameObject == null)
                {
                    Debug.LogWarning("Attempted to retrieve a destroyed object from the pool!");
                    return null;
                }
                
                if (!_spawnPositionResolver.TryGetValidSpawnPosition(out _spawnPosition))
                {
                    Debug.LogError("Failed to find a valid spawn position for the enemy!"); 
                    ReturnObject(enemy.gameObject);
                    return null;
                }
                enemy.transform.position = _spawnPosition;

                enemy.RecycleActivate();

                _activeObjects.Add(enemy);


                _levelController.CountAliveEnemy = _activeObjects.Count;
                return enemy.gameObject;
            }
        }

        return null;
    }

    public GameObject GetObjectByName(string name)
    {
        if (!_poolByName.ContainsKey(name) || _poolByName[name].Count == 0)
        {
            Debug.LogWarning($"No available enemies named '{name}' in the pool.");
            return null;
        }

        var enemy = _poolByName[name].Dequeue();

        if (enemy == null || enemy.gameObject == null)
        {
            Debug.LogWarning("Attempted to retrieve a destroyed object from the pool!");
            return null;
        }

                if (enemy is IBuildingEnemy buildingEnemy)
        {
            if (!_spawnPositionResolver.TryGetValidBuildingSpawnPosition(buildingEnemy, out _spawnPosition, enemy.Target.gameObject.transform.position))
            {
                Debug.LogError($"Failed to find a valid spawn position for static enemy: {name}");
                _poolByName[name].Enqueue(enemy);
                return null;
            }
            enemy.transform.position = _spawnPosition;
        }
        else
        {
            if (!_spawnPositionResolver.TryGetValidSpawnPosition(out _spawnPosition))
            {
                Debug.LogError("Failed to find a valid spawn position for movable enemy!");
                _poolByName[name].Enqueue(enemy);
                return null;
            }
            enemy.transform.position = _spawnPosition;
        }


        if (enemy.TriggerChecker != null)
            enemy.TriggerChecker.gameObject.transform.localPosition = Vector3.zero;

        enemy.RecycleActivate();

        _activeObjects.Add(enemy);

        _levelController.CountAliveEnemy = _activeObjects.Count;

        return enemy.gameObject;
    }

    public void ReturnObject(GameObject go)
    {
        if (go == null || go.gameObject == null)
        {
            Debug.LogWarning("Attempted to return a destroyed object to the pool!");
            return;
        }

        var enemy = go.GetComponent<Enemy>();

        enemy.CanAttack = false;

        string enemyName = enemy.UnitData.Name;

        if (_activeObjects.Contains(enemy))
        {
            enemy.RecycleDeactivate();

            if (!_poolByName.ContainsKey(enemyName))
            {
                _poolByName[enemyName] = new Queue<Enemy>();
            }
            _poolByName[enemyName].Enqueue(enemy);

            _activeObjects.Remove(enemy);
        }
        else
        {
            Debug.LogWarning($"Object was not active in pool! {enemyName} | IsDead = {enemy.IsDead}");
        }

        _levelController.CountAliveEnemy = _activeObjects.Count;
    }

    private void SpawnGameObjects(Player player)
    {
        foreach (var wave in _game.GameData.CurrentLevel.Waves)
        {
            foreach (var waveEnemy in wave.Enemies)
            {
                string enemyName = waveEnemy.EnemyProfile.GetBaseData().Name;

                if (!_poolByName.ContainsKey(enemyName))
                {
                    _poolByName[enemyName] = new Queue<Enemy>();
                }

                while (_poolByName[enemyName].Count < waveEnemy.CountEnemy)
                {
                    var enemy = _levelController.SpawnEnemy(waveEnemy.EnemyProfile);

                    if (enemy == null)
                    {
                        Debug.LogError($"Failed to instantiate enemy named '{enemyName}'");
                        continue;
                    }

                    enemy.SetActive(false);
                    enemy.CanAttack = false;
                    _poolByName[enemyName].Enqueue(enemy);
                }
            }
        }
    }

    public void ClearPool()
    {
        foreach (var queue in _poolByName.Values)
        {
            while (queue.Count > 0)
            {
                var enemy = queue.Dequeue();
                if (enemy.gameObject != null)
                {
                    UnityEngine.Object.Destroy(enemy.gameObject);
                }
            }
        }
        _poolByName.Clear();
        _activeObjects.Clear();
    }

    public int TotalObjectsInPool
    {
        get { return _poolByName.Sum(kvp => kvp.Value.Count); }
    }

    public void Dispose()
    {
        _spawnUnitEventManager.OnPlayerSpawn -= SpawnGameObjects;
    }
}