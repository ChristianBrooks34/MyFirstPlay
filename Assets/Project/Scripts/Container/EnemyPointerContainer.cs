using System;
using System.Collections.Generic;
using UnityEngine;


public class EnemyPointerContainer : Container<GameObject>
{
    public List<GameObject> EnemyPointers { get; private set; } = new List<GameObject>();

    public override void Add(GameObject go)
    {
        if (!EnemyPointers.Contains(go)) return;
        
        EnemyPointers.Add(go);
        go.SetActive(true);
    }

    public override void Remove(GameObject go)
    {
        if(EnemyPointers.Remove(go))
        {
            go.SetActive(false);
        }
    }
}
