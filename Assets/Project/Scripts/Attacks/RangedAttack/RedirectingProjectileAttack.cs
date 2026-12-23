using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class RedirectingProjectileAttack<TData> : BallAttack<TData> where TData : RangeAttackData
{
    public override void Attack()
    {
        if (!CanAttack()) return;

        SpawnProjectile();

        TriggerAttack();
    }

    protected override Unit GetTargetUnit()
    {
        if (unit is Enemy enemy)
        {
            return enemy.Target;
        }

        return null;
    }
    protected override Vector2 GetProjectileStartDirection()
    {
        return GetMonsterLookDirection();
    }

    protected Vector2 GetMonsterLookDirection()
    {
        if (unit == null) return Vector2.right;
        return unit.transform.localScale.x < 0 ? Vector2.left : Vector2.right;
    }

    protected async UniTaskVoid AttackCooldown(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            bool isCancelled = await UniTask.Delay((int)(AttackData.Cooldown * 1000), cancellationToken: token).SuppressCancellationThrow();
            if (isCancelled) return;

            if (CanAttack())
            {
                Attack();
            }
        }
    }

    public override bool CanAttack()
    {
        return base.CanAttack() && unit != null && !unit.IsDead;
    }
}
