using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;


public class EnemyPointerSpawner
{
    private readonly GameObject _prefabEnemyPointer;
    private readonly IInstantiator _instantiator;
    private readonly EnemyPointerContainer _enemyPointerContainer;

    public EnemyPointerSpawner(GameObject prefabEnemyPointer, IInstantiator instantiator,
        EnemyPointerContainer enemyPointerContainer)
    {
        _prefabEnemyPointer = prefabEnemyPointer;
        _instantiator = instantiator;
        _enemyPointerContainer = enemyPointerContainer;
    }

    public GameObject Spawn(Vector2 position = default, Quaternion? rotation = null, bool isActive = false)
    {
        var spawnRotation = rotation ?? Quaternion.identity;
        
        var go = _instantiator.InstantiatePrefab(
            _prefabEnemyPointer, 
            position, 
            spawnRotation, 
            _enemyPointerContainer.transform);

        go.SetActive(isActive);
                
        return go;
    }
}

