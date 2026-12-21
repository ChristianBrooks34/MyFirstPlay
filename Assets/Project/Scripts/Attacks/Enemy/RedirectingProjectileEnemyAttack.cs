using System.Threading;
using Zenject;

public class RedirectingProjectileEnemyAttack : RedirectingProjectileAttack<RangeAttackData>
{
    private CancellationTokenSource _cts;

    private void OnEnable()
    {
        StopAttackRoutine();
        _cts = new CancellationTokenSource();
        AttackCooldown(_cts.Token).Forget();
    }

    private void OnDisable()
    {
        StopAttackRoutine();
    }

    protected override void InitializeProjectile(Projectile projectile, Unit target)
    {
        if (projectile == null) return;

        var startDirection = GetProjectileStartDirection();

        if (target is Enemy enemy)
        {
            projectile.Initialized(startDirection, enemy);
            projectile.SetTarget(enemy.Target);
        }
        else
        {
            if (unit != null) projectile.Initialized(startDirection, unit);
            if (target != null) projectile.SetTarget(target);
        }
    }

    private void StopAttackRoutine()
    {
        if (_cts == null) return;

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }
}

