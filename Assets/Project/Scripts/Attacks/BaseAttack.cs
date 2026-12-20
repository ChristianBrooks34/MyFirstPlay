using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;


public abstract class BaseAttack : MonoBehaviour
{
    public AttackData AttackData;

    public event Action<BaseAttack> OnAttack;
    public event Action<BaseAttack> OnAttackStarted;
    public event Action<BaseAttack> OnAttackPerformed;

    protected bool canAttack = true;

    public virtual void Attack() { }

    public virtual void OnHit(GameObject gameObject) { }

    public virtual bool CanAttack() { return canAttack; }

    public async UniTaskVoid AttackLoop(float seconds, CancellationToken cancellationToken, Unit unit = null)
    {
        if (!CanAttack()) return;

        canAttack = false;

        bool isCancelled = await UniTask.Delay
                ((int)(seconds * 1000),cancellationToken: cancellationToken).SuppressCancellationThrow();

        if (!isCancelled)
        {
            canAttack = true;
            if (unit != null)
            {
                if (unit.CurrentAttack == null)
                {
                    Debug.LogError("unit.CurrentAttack = null");
                    return;
                }

                if (unit.CurrentAttack == this)
                {
                    unit.CurrentAttack = null;
                }
            }
        }
    }

    public void TriggerAttack()
    {
        OnAttack?.Invoke(this);
    }

    public void TriggerAttackStarted()
    {
        OnAttackStarted?.Invoke(this);
    }

    public void TriggerAttackPerformed()
    {
        OnAttackPerformed?.Invoke(this);
    }
}

public abstract class BaseAttack<TData> : BaseAttack where TData : AttackData
{
    public new TData AttackData
    {
        get => base.AttackData as TData;
        set => base.AttackData = value;
    }

    protected virtual void OnValidate()
    {
        if (base.AttackData != null && base.AttackData is not TData)
        {
            Debug.LogError($"[{name}] Ожидается конфиг типа {typeof(TData).Name}, но передан {base.AttackData.GetType().Name}!", this);
            base.AttackData = null;
        }
    }
}