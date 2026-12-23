using System.Threading;
using Cysharp.Threading.Tasks;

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

        Unit resolvedTarget = target is Enemy enemy ? enemy.Target : target;

        projectile.Initialized(AttackData.ProjectileProfile.BaseData, startDirection, unit, resolvedTarget);
    }

    private void StopAttackRoutine()
    {
        if (_cts == null) return;

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;
    }
}

