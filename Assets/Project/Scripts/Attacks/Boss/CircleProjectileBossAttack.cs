using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CircleProjectileBossAttack : BallAttack<CircleRangeAttackData>
{
    [SerializeField] private bool _isRandomSpawn;
    private Player _player;
    private Vector3 _centerCircle;

    [Inject]
    public void Construct(Player player)
    {
        _player = player;
    }

    public override void Attack()
    {
        if (!CanAttack() || ProjectilePool == null || unit == null || !unit.CanAttack) return;
        if (_player == null || _player.IsDead) return;

        _centerCircle = unit.transform.position;
        unit.CurrentAttack = this;

        TriggerAttack();

        List<Vector3> positions = _isRandomSpawn
            ? RandomPointGenerator.GetRandomPointOnCircle(AttackData.ProjectilesCount, 1f, _centerCircle)
            : PositionGenerator.GetPointInCircle(AttackData.ProjectilesCount, 1f, _centerCircle);

        for (var i = 0; i < positions.Count; i++)
        {
            SpawnAndInitializeProjectile(positions[i]);
        }
    }

    private void SpawnAndInitializeProjectile(Vector3 position)
    {
        var projectile = SpawnProjectileAtPosition(position);
        if (projectile == null) return;

        InitializeProjectile(projectile, GetTargetUnit());

        Action onExplosionHandler = null;
        onExplosionHandler = () =>
        {
            projectile.OnExplosion -= onExplosionHandler;
            ResetUnitAttack();
        };
        projectile.OnExplosion += onExplosionHandler;
    }

    private void ResetUnitAttack()
    {
        if (unit != null) unit.CurrentAttack = null;
    }

    protected override Unit GetTargetUnit()
    {
        return _player;
    }

    protected override void InitializeProjectile(Projectile projectile, Unit target)
    {
        var startDirection = (projectile.transform.position - unit.transform.position).normalized;

        projectile.Initialized(AttackData.ProjectileProfile.BaseData, startDirection, unit, target);
    }
}

