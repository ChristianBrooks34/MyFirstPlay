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
    private readonly Transform _parentContainer;
    private readonly IInstantiator _instantiator;

    public EnemyPointerSpawner(GameObject prefabEnemyPointer, Transform parentContainer, IInstantiator instantiator)
    {
        _prefabEnemyPointer = prefabEnemyPointer;
        _parentContainer = parentContainer;
        _instantiator = instantiator;
    }

    public GameObject Spawn(Vector2 position = default, Quaternion? rotation = null, bool isActive = false)
    {
        var spawnRotation = rotation ?? Quaternion.identity;
        
        var go = _instantiator.InstantiatePrefab(
            _prefabEnemyPointer, 
            position, 
            spawnRotation, 
            _parentContainer);

        go.SetActive(isActive);
        
        return go;
    }
}

