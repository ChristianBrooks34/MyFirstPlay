using System;
using UnityEngine;
using Zenject;

public class ProjectileTrigerChecker : MonoBehaviour
{
    private Projectile _cachedProjectile;
    private DamageRules _damageRules;

    [Inject]
    public void Construct(DamageRules damageRules)
    {
        _damageRules = damageRules;
    }

    private void Awake()
    {
        _cachedProjectile = GetComponent<Projectile>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_cachedProjectile == null || _cachedProjectile.IsExplosion || _cachedProjectile.IsDestroyed)
            return;

        var hitTarget = collision.gameObject;
        var targetInfo = hitTarget.GetComponentInParent<ITargetInfo>();

        if (targetInfo != null && _cachedProjectile.SourceUnit != null && _damageRules != null)
        {
            if (!_damageRules.CanDamage(_cachedProjectile.SourceUnit.Type, targetInfo.Type))
            {
                return;
            }
        }

        _cachedProjectile.NotifyHit(hitTarget);
    }
}
