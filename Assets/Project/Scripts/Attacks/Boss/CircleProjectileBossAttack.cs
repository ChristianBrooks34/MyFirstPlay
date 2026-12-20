using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CircleProjectileBossAttack : BallAttack<CircleRangeAttackData>
{
    [SerializeField] private bool _isRandomSpawn;

    private ProjectileContainer _projectileContainer;
    private IInstantiator _instantiator;
    private Player _player;
    private Vector3 spawnPosition;
    private Vector3 _centerCircle;

    [Inject]
    public void Construct(IInstantiator instantiator, ProjectileContainer projectileContainer, Player player)
    {
        _projectileContainer = projectileContainer;
        _instantiator = instantiator;
        _player = player;
    }

    public override void Attack()
    {
        if (!CanAttack() || _projectileContainer == null || unit == null || !unit.CanAttack) return;
        if (_player == null || _player.IsDead) return;

        _centerCircle = unit.transform.position;
        unit.CurrentAttack = this;

        TriggerAttack();

        List<Vector3> positions = new List<Vector3>();

        if (_isRandomSpawn)
        {
            positions = RandomPointGenerator.GetRandomPointOnCircle(AttackData.ProjectilesCount, 1f, _centerCircle);
        }
        else
        {
            positions = PositionGenerator.GetPointInCircle(AttackData.ProjectilesCount, 1f, _centerCircle);
        }

        for (var i = 0; i < positions.Count; i++)
        {
            SpawnProjectileAtPosition(_instantiator, _projectileContainer, positions[i]);
        }
    }

    private void SpawnProjectileAtPosition(IInstantiator instantiator, ProjectileContainer projectileContainer, Vector3 position)
    {
        if (ballPrefab == null) return;

        var ball = InstantiateProjectile(instantiator, projectileContainer, position);
        var projectile = ball.GetComponent<Projectile>();

        InitializeProjectile(projectile, _player);

        var projectileTrigger = ball.GetComponent<ProjectileTrigerChecker>();
        if (projectileTrigger != null)
        {
            projectileTrigger.OnProjectileHit += HandleProjectileHit;
        }

        projectile.OnExplosion += ResetUnitAttack;
    }

    private void ResetUnitAttack()
    {
        if (unit != null) unit.CurrentAttack = null;
    }

    protected override GameObject InstantiateProjectile(IInstantiator instantiator, ProjectileContainer projectileContainer, Vector3 spawnPosition)
    {
        return InstantiateProjectile(instantiator, projectileContainer, spawnPosition);
    }

    protected override void InitializeProjectile(Projectile projectile, Unit target)
    {
        var startDirection = unit.transform.position - projectile.transform.position;

        projectile.Initialized(startDirection, unit);
        projectile.SetTarget(target);
    }
}

