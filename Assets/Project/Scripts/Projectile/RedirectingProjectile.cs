using UnityEngine;
using Zenject;

public class RedirectingProjectile : Projectile
{
    public override ProjectileContainer ProjectileContainer { get; protected set; }
    public override BaseProjectileMovement ProjectileMovement { get; protected set; }

    private float _homingTimer;
    private bool _isHomingActive = true;
    private bool _isHomingStarted = false;

    private RedirectingProjectileData RedirectingData => ((RedirectingProjectileProfile)Profile).RedirectingData;

    [Inject]
    public void Construct(ProjectileContainer projectileContainer)
    {
        ProjectileContainer = projectileContainer;
        ProjectileMovement = GetComponent<RedirectingProjectileMovement>();
        ProjectileContainer.Add(ProjectileMovement);

        ProjectileTrigerChecker = GetComponent<ProjectileTrigerChecker>();
        Explosion.OnCanceled += OnExplosionCanceled;
        OnExplosion += DisableComponents;

        TimeLiveCooldown().Forget();
    }

    public override void Initialized(Vector2 direction, Unit sourceUnit = null)
    {
        if (sourceUnit != null) Profile.BaseData.SourceUnit = sourceUnit;

        Direction = direction;
        _homingTimer = 0f;
        _isHomingStarted = false;
        _isHomingActive = true;
        
        TriggerInitialize();
    }

    private void Update()
    {
        UpdateDirectionToTarget();
    }

    private void UpdateDirectionToTarget()
    {
        if (!_isHomingActive || Target == null || Target.IsDead)
            return;

        if (!_isHomingStarted)
        {
            _homingTimer += Time.deltaTime;
            if (_homingTimer >= RedirectingData.HomingDelay)
            {
                _isHomingStarted = true;
                _homingTimer = 0f;
            }
            return;
        }

        _homingTimer += Time.deltaTime;

        if (_homingTimer >= RedirectingData.HomingDuration)
        {
            _isHomingActive = false;
            return;
        }

        Vector2 toTarget = (Target.transform.position - transform.position).normalized;
        Direction = Vector2.Lerp(Direction, toTarget, _homingTimer / RedirectingData.HomingDuration);
    }
}
