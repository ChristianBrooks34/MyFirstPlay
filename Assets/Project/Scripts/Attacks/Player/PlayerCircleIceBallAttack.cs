using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using Zenject;


public class PlayerCircleIceBallAttack : BallAttack<PlayerCircleRangeAttackData>
{
    private IInstantiator _instantiator;
    private PlayerEventManager _playerEventManager;
    private ProjectileContainer _projectileContainer;

    private bool _isSubscribed;

    [Inject]
    public void Construct(ProjectileContainer projectileContainer, PlayerEventManager playerEventManager, IInstantiator instantiator)
    {
        _projectileContainer = projectileContainer;
        _playerEventManager = playerEventManager;
        _instantiator = instantiator;
    }

    private void OnEnable() => ToggleSubscription(true);
    private void OnDisable() => ToggleSubscription(false);
    private void OnDestroy() => ToggleSubscription(false);

    private void ToggleSubscription(bool subscribe)
    {
        if (_playerEventManager == null) return;

        if (subscribe)
        {
            if (_isSubscribed) return;
            _playerEventManager.OnCircleBallAttackStart += Attack;
            _isSubscribed = true;
        }
        else
        {
            if (!_isSubscribed) return;
            _playerEventManager.OnCircleBallAttackStart -= Attack;
            _isSubscribed = false;
        }
    }

    public override void Attack()
    {
        if (unit.CurrentAttack == this || !CanAttack()) return;

        unit.CurrentAttack = this;

        TriggerAttack();
        SpawnProjectile();

        AttackLoop(unit.CurrentAttack.AttackData.Cooldown, unit.GetCancellationTokenOnDestroy(), unit).Forget();
    }

    public override void SpawnProjectile(IInstantiator instantiator = null, ProjectileContainer projectileContainer = null)
    {
        List<Vector3> positions = PositionGenerator.GetPointInCircle(AttackData.ProjectilesCount, 0.1f, pointSpawnBall.position);

        foreach (var position in positions)
        {        
            if (instantiator == null) instantiator = _instantiator;

            var ball = instantiator.InstantiatePrefab(AttackData.ProjectileProfile.Prefab, position, Quaternion.identity, _projectileContainer.transform);

            ball.name = "Projectile " + Time.frameCount;

            var currentProjectile = ball.GetComponent<Projectile>();

            if (currentProjectile != null)
            {
                currentProjectile.Initialized(position - pointSpawnBall.position, unit);

                ScaleUpBall(0f, currentProjectile.transform.localScale.x, 0.2f, currentProjectile, ball.GetCancellationTokenOnDestroy()).Forget();

                currentProjectile.OnExplosion += ResetUnitAttack;
            }

            var currentTrigger = ball.GetComponent<ProjectileTrigerChecker>();
            if (currentTrigger != null)
            {
                currentTrigger.OnProjectileHit += HandleProjectileHit;
            }
        }
    }

    private void ResetUnitAttack()
    {
        if (unit != null) unit.CurrentAttack = null;
    }

    private async UniTaskVoid ScaleUpBall(float startScale, float endScale, float maxTimeInSeconds, Projectile ball, System.Threading.CancellationToken cancellationToken)
    {
        float currentTime = 0f;
        var coefficient = 1f / maxTimeInSeconds;

        while (currentTime < maxTimeInSeconds)
        {
            if (cancellationToken.IsCancellationRequested || ball == null || ball.gameObject == null) return;

            var scale = Mathf.Lerp(startScale, endScale, coefficient * currentTime);
            ball.transform.localScale = new Vector3(scale, scale, scale);

            currentTime += Time.deltaTime;

            bool isCancelled = await UniTask.DelayFrame(1, cancellationToken: cancellationToken).SuppressCancellationThrow();
            if (isCancelled) return;
        }
    }
}

