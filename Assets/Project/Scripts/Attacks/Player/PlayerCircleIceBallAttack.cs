using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;


public class PlayerCircleIceBallAttack : BallAttack<PlayerCircleRangeAttackData>
{
    private PlayerEventManager _playerEventManager;

    private bool _isSubscribed;

    [Inject]
    public void Construct(PlayerEventManager playerEventManager)
    {
        _playerEventManager = playerEventManager;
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

    public override void SpawnProjectile()
    {
        if (pointSpawnBall == null || AttackData?.ProjectileProfile?.Prefab == null || ProjectilePool == null) return;

        List<Vector3> positions = PositionGenerator.GetPointInCircle(AttackData.ProjectilesCount, 0.1f, pointSpawnBall.position);

        float targetScale = AttackData.ProjectileProfile.Prefab.transform.localScale.x;

        foreach (var position in positions)
        {
            var currentProjectile = SpawnProjectileAtPosition(position);

            if (currentProjectile != null)
            {
                Vector2 direction = (position - pointSpawnBall.position).normalized;

                currentProjectile.Initialized(AttackData.ProjectileProfile.BaseData, direction, unit, GetTargetUnit());

                ScaleUpBall(0f, targetScale, 0.2f, currentProjectile, currentProjectile.GetCancellationTokenOnDestroy()).Forget();

                Action onExplosionHandler = null;
                onExplosionHandler = () =>
                {
                    currentProjectile.OnExplosion -= onExplosionHandler;
                    ResetUnitAttack();
                };
                currentProjectile.OnExplosion += onExplosionHandler;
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
            if (cancellationToken.IsCancellationRequested || ball == null || !ball.gameObject.activeInHierarchy || ball.IsExplosion)
                return;

            var scale = Mathf.Lerp(startScale, endScale, coefficient * currentTime);
            ball.transform.localScale = new Vector3(scale, scale, scale);

            currentTime += Time.deltaTime;

            bool isCancelled = await UniTask.DelayFrame(1, cancellationToken: cancellationToken).SuppressCancellationThrow();
            if (isCancelled) return;

        }

        if (ball != null && ball.gameObject != null)
        {
            ball.transform.localScale = new Vector3(endScale, endScale, endScale);
        }
    }
}

