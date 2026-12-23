using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using Zenject;

public class BuildingTurretAttack : BallAttack<RangeAttackData>
{
    private BulletsContainer _bulletsContainer;
    private IInstantiator _instantiator;
    private TargetLocator _targetLocator;
    private TurretBuilding _turretBuilding;
    private CancellationTokenSource _cancellationTokenSource;
    private BuildingEventManager _buildingEventManager;
    private ProjectileTrigerChecker _projectileTrigger;

    private bool _isDestroyed = false;

    [Inject]
    public void Construct(TargetLocator targetLocator, BuildingEventManager buildingEventManager)
    {
        _targetLocator = targetLocator;
        _buildingEventManager = buildingEventManager;

        _turretBuilding = GetComponent<TurretBuilding>();

        if (_turretBuilding == null)
        {
            Debug.LogError($"[{nameof(BuildingTurretAttack)}] TurretBuilding component is missing!");
        }
        else
        {
            unit = _turretBuilding.SourceUnit;
        }

        _buildingEventManager.OnInitialize += StartAttack;
    }

    private void StartAttack()
    {
        if (_cancellationTokenSource != null && !_cancellationTokenSource.Token.IsCancellationRequested)
            return;

        _cancellationTokenSource = new CancellationTokenSource();
        MainCombatLoop(_cancellationTokenSource.Token).Forget();
    }

    public override void Attack()
    {
        if (_isDestroyed || !gameObject.activeInHierarchy || _turretBuilding == null)
            return;

        if (_turretBuilding.Target != null && !_turretBuilding.Target.IsDead)
        {
            SpawnProjectile();
        }
        else
        {
            _turretBuilding.Target = null;
        }
    }

    protected override Vector2 GetProjectileStartDirection()
    {
        if (_turretBuilding?.Target == null || pointSpawnBall == null)
            return Vector2.right;

        return (_turretBuilding.Target.transform.position - pointSpawnBall.position).normalized;
    }

    protected override Unit GetTargetUnit()
    {
        return _turretBuilding != null ? _turretBuilding.Target : null;
    }

    private async UniTask MainCombatLoop(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && !_isDestroyed)
            {
                if (!IsObjectValid())
                    break;

                if (_turretBuilding.CurrentState != BuildingState.Completed)
                {
                    try
                    {
                        await UniTask.DelayFrame(10, cancellationToken: cancellationToken);
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                    continue;
                }

                _turretBuilding.Target = _targetLocator.GetNearestEnemy(transform, _turretBuilding.TurretProfile.Data.DetectionRadius);

                if (_turretBuilding.Target == null)
                {
                    try
                    {
                        await WaitSearchDelay(cancellationToken);
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                    continue;
                }

                await AttackTargetLoop(cancellationToken);

                if (IsObjectValid())
                    _turretBuilding.Target = null;
            }
        }
        catch (Exception ex) when (!(ex is OperationCanceledException))
        {
            if (!_isDestroyed)
            {
                Debug.LogError($"[{nameof(BuildingTurretAttack)}] Error in combat loop:\n{ex}");
            }
        }
    }

    private async UniTask WaitSearchDelay(CancellationToken cancellationToken)
    {
        await UniTask.Delay((int)(AttackData.Cooldown * 1000 / 2),
            cancellationToken: cancellationToken);
    }

    private async UniTask AttackTargetLoop(CancellationToken cancellationToken)
    {
        while (_turretBuilding.Target != null && !_turretBuilding.Target.IsDead &&
            !cancellationToken.IsCancellationRequested && !_isDestroyed)
        {
            if (!IsObjectValid())
                break;

            try
            {
                await WaitAttackCooldown(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (IsObjectValid())
            {
                Attack();
            }
        }
    }

    private async UniTask WaitAttackCooldown(CancellationToken cancellationToken)
    {
        await UniTask.Delay((int)(AttackData.Cooldown * 1000),
            cancellationToken: cancellationToken);
    }

    private bool IsObjectValid()
    {
        return !_isDestroyed &&
               _turretBuilding != null &&
               gameObject != null &&
               gameObject.activeInHierarchy &&
               this != null;
    }
    
    private void OnDestroy()
    {
        _isDestroyed = true;

        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();

        if (_buildingEventManager != null)
        {
            _buildingEventManager.OnInitialize -= StartAttack;
        }
    }
}
