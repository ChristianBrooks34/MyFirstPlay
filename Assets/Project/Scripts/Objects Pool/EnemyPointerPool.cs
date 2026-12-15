using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPointerPool : IObjectPool
{
    private HashSet<GameObject> _activeObjects = new HashSet<GameObject>();

    public GameObject GetObject()
    {
        throw new NotImplementedException();
    }

    public void ReturnObject(GameObject go)
    {
        throw new NotImplementedException();
    }
}
