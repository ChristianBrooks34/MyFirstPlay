using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class BulletTurretAttack : BallAttack<RangeAttackData>
{    private Turret _turret;

    [Inject]
    public void Construct(Turret turret, IInstantiator instantiator)
    {
        _turret = turret;
        unit = _turret;

        AttackCooldown(this.GetCancellationTokenOnDestroy()).Forget(); 
    }

    public override void Attack()
    {
        if (!CanAttack()) return;
        
        unit.CurrentAttack = this;

        TriggerAttack();
        SpawnProjectile();
    }

    protected override Unit GetTargetUnit()
    {
        return _turret != null ? _turret.Target : null;
    }

    protected override void InitializeProjectile(Projectile projectile, Unit target)
    {
        if (_turret != null && _turret.CenterRotateHead != null)
        {
            projectile.transform.rotation = _turret.CenterRotateHead.rotation;
        }

        base.InitializeProjectile(projectile, target);

        Action onExplosionHandler = null;
        onExplosionHandler = () =>
        {
            projectile.OnExplosion -= onExplosionHandler;
            if (unit != null) unit.CurrentAttack = null;
        };
        projectile.OnExplosion += onExplosionHandler;
    }

    private async UniTaskVoid AttackCooldown(System.Threading.CancellationToken token)
    {
        bool isCancelled = await UniTask.Delay(UnityEngine.Random.Range(0, 1000), cancellationToken: token).SuppressCancellationThrow();
        if (isCancelled) return;

        while (!token.IsCancellationRequested)
        {
            isCancelled = await UniTask.Delay((int)(AttackData.Cooldown * 1000), cancellationToken: token).SuppressCancellationThrow();
            if (isCancelled) return;

            if (CanAttack())
            {
                Attack();
            }
        }
    }

    public override bool CanAttack()
    {
        return _turret != null && _turret.Target != null && !_turret.Target.IsDead &&
               unit != null && !unit.IsDead && unit.CanAttack && base.CanAttack();
    }
}
