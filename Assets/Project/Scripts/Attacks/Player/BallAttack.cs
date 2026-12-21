using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using Zenject;

public class BallAttack<TData> : RangedAttack<TData> where TData : RangeAttackData
{
    [SerializeField] protected Transform pointSpawnBall;
    [SerializeField] protected Unit unit;
    private DamageRules _damageRules;

    [Inject]
    public void Construct(DamageRules damageRules)
    {
        _damageRules = damageRules;
    }

    public override void Attack()
    {
        if (unit.CurrentAttack == this || !CanAttack()) return;

        unit.CurrentAttack = this;

        TriggerAttack();
        SpawnProjectile();

        AttackLoop(unit.CurrentAttack.AttackData.Cooldown, unit.GetCancellationTokenOnDestroy(), unit).Forget();
    }

    public override void OnHit(GameObject hitTarget)
    {
        if (Projectile == null)
        {
            Debug.LogError($"[{GetType().Name}] Projectile component is missing!");
            return;
        }

        var targetInfo = hitTarget.GetComponentInParent<ITargetInfo>();
        if (targetInfo != null)
        {
            var sourceUnit = Projectile.Profile.BaseData.SourceUnit;

            if (sourceUnit != null && !_damageRules.CanDamage(sourceUnit.Type, targetInfo.Type))
            {
                return;
            }
        }

        Projectile.ActiveExplosive(hitTarget);
    }

    public virtual void SpawnProjectile(IInstantiator instantiator = null, ProjectileContainer projectileContainer = null)
    {
        if (pointSpawnBall == null || AttackData?.ProjectileProfile?.Prefab == null || 
            projectileContainer == null || instantiator == null) return;

        var ball = InstantiateProjectile(instantiator, projectileContainer);

        var projectile = ball.GetComponent<Projectile>();

        InitializeProjectile(projectile, unit);

        var projectileTrigger = ball.GetComponent<ProjectileTrigerChecker>();

        if (projectileTrigger != null)
        {
            projectileTrigger.OnProjectileHit += HandleProjectileHit;
        }
    }

    private void ResetUnitAttack()
    {
        if (unit != null)
        {
            unit.CurrentAttack = null;
        }
    }

    protected virtual GameObject InstantiateProjectile(IInstantiator instantiator, ProjectileContainer projectileContainer)
    {
        var ball = instantiator.InstantiatePrefab(
                AttackData.ProjectileProfile.Prefab, pointSpawnBall.position, Quaternion.identity, projectileContainer.transform);

        ball.name = "Projectile " + Time.frameCount;

        return ball;
    }

    protected virtual GameObject InstantiateProjectile(IInstantiator instantiator, ProjectileContainer projectileContainer, Vector3 spawnPosition)
    {
        var ball = instantiator.InstantiatePrefab(
                AttackData.ProjectileProfile.Prefab, spawnPosition, Quaternion.identity, projectileContainer.transform);

        ball.name = "Projectile " + Time.frameCount;

        return ball;
    }

    protected virtual void InitializeProjectile(Projectile projectile, Unit target)
    {
        var startDirection = GetProjectileStartDirection();

        projectile.Initialized(startDirection, unit);
        projectile.SetTarget(target);
    }

    protected virtual Vector2 GetProjectileStartDirection()
    {
        return Vector2.zero;
    }

    protected virtual void HandleProjectileHit(Projectile projectile, GameObject hitTarget)
    {
        var targetInfo = hitTarget.GetComponentInParent<ITargetInfo>();
        if (targetInfo != null)
        {
            var sourceUnit = projectile.Profile.BaseData.SourceUnit;
            if (sourceUnit != null && !_damageRules.CanDamage(sourceUnit.Type, targetInfo.Type))
            {
                return;
            }
        }

        if (projectile != null && projectile.TryGetComponent<ProjectileTrigerChecker>(out var projectileTrigger))
        {
            projectileTrigger.OnProjectileHit -= HandleProjectileHit;
        }

        Projectile = projectile;
        OnHit(hitTarget);
    }
}
