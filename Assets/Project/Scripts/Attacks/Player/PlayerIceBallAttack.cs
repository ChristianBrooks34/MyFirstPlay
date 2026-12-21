using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using Zenject;

public class PlayerIceBallAttack : BallAttack<PlayerRangeAttackData>
{
    private IInstantiator _instantiator;
    private WeaponUpDownAnimationController _weaponUpDownAnimationController;
    private ProjectileContainer _projectileContainer;
    private Camera _mainCamera;
    private PlayerEventManager _playerEventManager;
    private bool _isSubscribed;
    private bool _isCooldownAttackFinish;

    [Inject]
    public void Construct(ProjectileContainer projectileContainer, WeaponUpDownAnimationController weaponUpDownAnimationController,
        PlayerEventManager playerEventManager, IInstantiator instantiator)
    {
        _playerEventManager = playerEventManager;
        _projectileContainer = projectileContainer;
        _weaponUpDownAnimationController = weaponUpDownAnimationController;
        _instantiator = instantiator;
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
        return _mainCamera.ScreenToWorldPoint(Input.mousePosition);
    }

    public override void SpawnProjectile(IInstantiator instantiator = null, ProjectileContainer projectileContainer = null)
    {
        if (pointSpawnBall == null || AttackData.ProjectileProfile.Prefab == null || _projectileContainer == null) return;

        if (instantiator == null) instantiator = _instantiator;
        
        var ball = instantiator.InstantiatePrefab(AttackData.ProjectileProfile.Prefab, pointSpawnBall.position, Quaternion.identity, _projectileContainer.transform);

        ball.name = "Projectile " + Time.frameCount;

        var currentProjectile = ball.GetComponent<Projectile>();

        if (currentProjectile != null)
        {
            currentProjectile.Initialized(GetMouseWorldPosition() - pointSpawnBall.position, unit);

            ScaleUpBall(0f, currentProjectile.transform.localScale.x, 0.2f, currentProjectile, ball.GetCancellationTokenOnDestroy()).Forget();

            currentProjectile.OnExplosion += ResetUnitAttack;
        }

        var currentTrigger = ball.GetComponent<ProjectileTrigerChecker>();

        if (currentTrigger != null)
        {
            currentTrigger.OnProjectileHit += HandleProjectileHit;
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
            if (cancellationToken.IsCancellationRequested || ball == null || ball.gameObject == null) return;

            var scale = Mathf.Lerp(startScale, endScale, coefficient * currentTime);
            ball.transform.localScale = new Vector3(scale, scale, scale);

            currentTime += Time.deltaTime;

            bool isCancelled = await UniTask.DelayFrame(1, cancellationToken: cancellationToken).SuppressCancellationThrow();
            if (isCancelled) return;
        }
    }
}
