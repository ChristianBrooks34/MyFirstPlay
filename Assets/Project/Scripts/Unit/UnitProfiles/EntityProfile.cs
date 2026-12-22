using System;

using UnityEngine;

public abstract class EntityProfile : ScriptableObject
{
    public GameObject Prefab;
    public GameObject HealthBarPrefab;

    public abstract BaseEntityData GetBaseData();
    public virtual void InitializeData() { }
}

public abstract class EntityProfile<TData> : EntityProfile where TData : BaseEntityData
{
    [SerializeField] private TData _data;

    public TData Data
    {
        get => _data;
        set
        {
            if (value == null) return;
            _data = value;
        }
    }

    public override BaseEntityData GetBaseData() => _data;
}


