using System.Collections.Generic;
using UnityEngine;

public class EnemyPointerPool : IObjectPool
{
    private readonly EnemyPointerSpawner _enemyPointerSpawner;
    private readonly Game _game;
    private readonly EnemyPointerContainer _enemyPointerContainer;
    private Stack<GameObject> _disabledObjects = new Stack<GameObject>();
    private HashSet<GameObject> _activeObjects = new HashSet<GameObject>();

    public EnemyPointerPool(EnemyPointerSpawner enemyPointerSpawner, Game game, EnemyPointerContainer enemyPointerContainer)
    {
        _enemyPointerContainer = enemyPointerContainer;
        _enemyPointerSpawner = enemyPointerSpawner;
        _game = game;

        int countObject = 0;

        foreach (var e in _game.GameData.CurrentLevel.Waves)
        {
            if (countObject < e.Enemies.Count)
            {
                countObject = e.Enemies.Count;
            }
        }

        SpawnEnemyPointers(countObject);
    }

    public GameObject GetObject()
    {
        GameObject go = _disabledObjects.Count > 0 ? _disabledObjects.Pop() : _enemyPointerSpawner.Spawn();

        if (go == null) { Debug.LogError("go == null"); return null; }

        _activeObjects.Add(go);

        _enemyPointerContainer.Add(go);

        return go;
    }

    public void ReturnObject(GameObject go)
    {
        if (go == null) { Debug.LogError("go == null"); return;}

        if (_activeObjects.Remove(go))
        {
            _enemyPointerContainer.Remove(go);

            go.SetActive(false);

            _disabledObjects.Push(go);
        }
    }

    private void SpawnEnemyPointers(int count)
    {
        for (int i = 0; i < count; i++)
        {
            _disabledObjects.Push(_enemyPointerSpawner.Spawn());
        }
    }
}
