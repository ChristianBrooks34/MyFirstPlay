using System;
using System.Collections.Generic;
using UnityEngine;


public class EnemyPointerContainer : Container<GameObject>
{
    public List<GameObject> EnemyPointers { get; private set; } = new List<GameObject>();

    public override void Add(GameObject go)
    {
        go.transform.SetParent(gameObject.transform);
    }

    public override void Remove(GameObject go)
    {
        if(EnemyPointers.Contains(go))
        {
            go.transform.SetParent(null);
        }
    }
}
