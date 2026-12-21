using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class BulletTurretAttack : BallAttack<RangeAttackData>
{
    private IInstantiator _instantiator;
    private Turret _turret;

    [Inject]
    public void Construct(Turret turret, IInstantiator instantiator)
    {
        _instantiator = instantiator;
        _turret = turret;

        AttackCooldown().Forget();
    }

    public override void Attack()
    {
        if (!CanAttack()) return;
        
        unit.CurrentAttack = this;

        TriggerAttack();
        SpawnProjectile();
    }

    public override void OnHit(GameObject gameObject)
    {
        if (Projectile == null)
        {
            Debug.LogError("Projectile component is missing!");
            return;
        }

        Projectile.ActiveExplosive(gameObject);
    }

    public override void SpawnProjectile(IInstantiator instantiator = null, ProjectileContainer projectileContainer = null)
    {
        if (pointSpawnBall == null || gameObject == null) return;

        var ball = _instantiator.InstantiatePrefab
            (AttackData.ProjectileProfile.Prefab, pointSpawnBall.position, Quaternion.identity, null);

        ball.name = "Projectile " + Time.frameCount;

        ball.transform.rotation = _turret.CenterRotateHead.rotation;

        var projectile = ball.GetComponent<Projectile>();

        var direction = _turret.PointBulletSpawn.position - _turret.CenterRotateHead.position;

        projectile.Initialized(direction, _turret);

        var projectileTrigger = ball.GetComponent<ProjectileTrigerChecker>();

        if (projectileTrigger != null)
        {
            projectileTrigger.OnProjectileHit += HandleProjectileHit;
        }

        projectile.OnExplosion += () => unit.CurrentAttack = null;
    }

    private async UniTaskVoid AttackCooldown()
    {
        var token = this.GetCancellationTokenOnDestroy();

        bool isCancelled = await UniTask.Delay(Random.Range(0, 1000), cancellationToken: token).SuppressCancellationThrow();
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
        return !_turret.Target.IsDead && !unit.IsDead && unit.CanAttack && base.CanAttack();
    }
}
