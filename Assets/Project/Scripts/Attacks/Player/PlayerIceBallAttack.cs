using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using Zenject;

public class PlayerIceBallAttack : BallAttack<PlayerRangeAttackData>
{
    private WeaponUpDownAnimationController _weaponUpDownAnimationController;
    private Camera _mainCamera;
    private PlayerEventManager _playerEventManager;
    private bool _isSubscribed;
    private bool _isCooldownAttackFinish;

    [Inject]
    public void Construct(WeaponUpDownAnimationController weaponUpDownAnimationController, PlayerEventManager playerEventManager)
    {
        _playerEventManager = playerEventManager;
        _weaponUpDownAnimationController = weaponUpDownAnimationController;
    }

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void OnEnable() => ToggleSubscription(true);
    private void OnDisable() => ToggleSubscription(false);
    private void OnDestroy() => ToggleSubscription(false);

    private void ToggleSubscription(bool subscribe)
    {
        if (_weaponUpDownAnimationController == null) return;

        if (subscribe)
        {
            if (_isSubscribed) return;

            _playerEventManager.OnCooldownAttackFinished += OnCooldownAttackFinish;
            _playerEventManager.OnCooldownAttackStarted += OnCooldownAttackStart;

            _weaponUpDownAnimationController.Attack += Attack;
            _isSubscribed = true;
        }
        else
        {
            if (!_isSubscribed) return;

            _playerEventManager.OnCooldownAttackFinished -= OnCooldownAttackFinish;
            _playerEventManager.OnCooldownAttackStarted -= OnCooldownAttackStart;

            _weaponUpDownAnimationController.Attack -= Attack;
            _isSubscribed = false;
        }
    }

    private void OnCooldownAttackFinish() => _isCooldownAttackFinish = true;

    private void OnCooldownAttackStart() => _isCooldownAttackFinish = false;

    public override bool CanAttack()
    {
        return base.CanAttack();
    }

    private Vector3 GetMouseWorldPosition()
    {
        if (_mainCamera == null) _mainCamera = Camera.main;

        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = 0f;

        return worldPos;
    }

    public override void SpawnProjectile()
    {
        if (pointSpawnBall == null || AttackData?.ProjectileProfile?.Prefab == null || ProjectilePool == null) return;

        var currentProjectile = SpawnProjectileAtPosition(pointSpawnBall.position);

        if (currentProjectile != null)
        {
            Vector2 direction = ((Vector2)(GetMouseWorldPosition() - pointSpawnBall.position)).normalized;

            currentProjectile.Initialized(AttackData.ProjectileProfile.BaseData, direction, unit, GetTargetUnit());

            float targetScale = AttackData.ProjectileProfile.Prefab.transform.localScale.x;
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

    private void ResetUnitAttack()
    {
        if (unit != null) unit.CurrentAttack = null;
    }

    private async UniTaskVoid ScaleUpBall(float startScale, float endScale, float maxTimeInSeconds, Projectile ball,
        CancellationToken cancellationToken)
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
