using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public interface IUnit<TProfile, TData> where TProfile : EntityProfile where TData : BaseEntityData
{
    TProfile UnitProfile { get; set; }
    TData UnitData { get; set; }
}

public abstract class Unit : MonoBehaviour, IUnit<EntityProfile, BaseEntityData>, ITargetInfo
{
    [NonSerialized] public BaseAttack CurrentAttack;

    public Transform PointDropSpawn;

    [SerializeField] private EntityType _type = EntityType.Building;
    public EntityType Type => _type;
    public bool CanAttack { get; set; } = false;
    public bool IsDead { get; protected set; } = false;
    public Health Health { get; set; }
    public EntityProfile UnitProfile { get; set; }
    public BaseEntityData UnitData { get; set; }

    public virtual float CalculateTotalDamage() { return 0; }

    public virtual void Initialize(EntityProfile profile)
    {
        UnitProfile = profile;
        UnitData = profile.GetBaseData();;
    }

    public async UniTaskVoid DeadRoutine(Action action, float seconds, System.Threading.CancellationToken cancellationToken)
    {
        bool isCancelled = await UniTask.Delay((int)(seconds * 1000), cancellationToken: cancellationToken).SuppressCancellationThrow();
        if (isCancelled || this == null || gameObject == null) return;

        action?.Invoke();
    }

    public float GetHealthInProcent()
    {
        if (Health == null || Health.MaxValue <= 0) return 0f;
        return (float)Health.CurrentValue / Health.MaxValue;
    }
}
