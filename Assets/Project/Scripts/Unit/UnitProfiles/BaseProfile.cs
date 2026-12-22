using UnityEngine;

public abstract class BaseProfile<T> : ScriptableObject where T : BaseData
{
    [SerializeField] private T _data;

    public virtual T BaseData
    {
        get => _data;
        set
        {
            if (value == null) return;
            _data = value;
        }
    }
}


