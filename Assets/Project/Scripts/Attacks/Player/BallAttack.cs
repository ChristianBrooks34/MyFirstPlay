using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using Zenject;

public class BallAttack<TData> : RangedAttack<TData> where TData : RangeAttackData
{
    [SerializeField] protected Transform pointSpawnBall;
    [SerializeField] protected Unit unit;

    protected ProjectilePool ProjectilePool { get; private set; }

    [Inject]
    public void Construct(ProjectilePool projectilePool)
    {
        ProjectilePool = projectilePool;
    }

    public override void Attack()
    {
        if (unit.CurrentAttack == this || !CanAttack()) return;

        unit.CurrentAttack = this;

        TriggerAttack();
        SpawnProjectile();

        AttackLoop(unit.CurrentAttack.AttackData.Cooldown, unit.GetCancellationTokenOnDestroy(), unit).Forget();
    }

    public virtual void SpawnProjectile()
    {
        if (pointSpawnBall == null || AttackData?.ProjectileProfile == null || ProjectilePool == null) return;

        var projectile = SpawnProjectileAtPosition(pointSpawnBall.position);

        if (projectile != null)
        {
            InitializeProjectile(projectile, GetTargetUnit());
        }
    }

    private void ResetUnitAttack()
    {
        if (unit != null)
        {
            unit.CurrentAttack = null;
        }
    }
    
    protected virtual Projectile SpawnProjectileAtPosition(Vector3 spawnPosition, Transform customParent = null)
    {
        if (AttackData?.ProjectileProfile == null || ProjectilePool == null)
            return null;

        return ProjectilePool.GetProjectile(AttackData.ProjectileProfile, spawnPosition, customParent);
    }

    protected virtual void InitializeProjectile(Projectile projectile, Unit target)
    {
        var startDirection = GetProjectileStartDirection();

        projectile.Initialized(AttackData.ProjectileProfile.BaseData, startDirection, unit, target);
    }

    protected virtual Vector2 GetProjectileStartDirection()
    {
        return Vector2.zero;
    }

    protected virtual Unit GetTargetUnit()
    {
        return null;
    }
}
