using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class RedirectingProjectileAttack<TData> : BallAttack<TData> where TData : RangeAttackData
{
    private ProjectileContainer _projectileContainer;
    private IInstantiator _instantiator;
    private DamageRules _damageRules;

    [Inject]
    public void Construct(IInstantiator instantiator, ProjectileContainer projectileContainer, DamageRules damageRules)
    {
        _projectileContainer = projectileContainer;
        _instantiator = instantiator;
        _damageRules = damageRules;
    }

    public override void Attack()
    {
        if (!CanAttack()) return;

        SpawnProjectile(_instantiator, _projectileContainer);

        TriggerAttack();
    }

    public override void OnHit(GameObject hitTarget)
    {
        if (Projectile == null)
        {
            Debug.LogError("Projectile component is missing!");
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

    protected override void HandleProjectileHit(Projectile projectile, GameObject gameObject)
    {
        Projectile = projectile;
        OnHit(gameObject);
    }

    public override bool CanAttack()
    {
        return base.CanAttack() && unit != null && !unit.IsDead;
    }
}
