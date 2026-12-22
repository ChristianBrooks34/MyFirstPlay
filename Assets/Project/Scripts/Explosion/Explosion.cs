using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class Explosion : MonoBehaviour
{
    private Animator _animator;
    private DamageRules _damageRules;

    public event Action OnCanceled;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    [Inject]
    public void Construct(DamageRules damageRules)
    {
        _damageRules = damageRules;
    }

    public void Explosive(Projectile projectile, GameObject directHitGameObject = null)
    {
        if (projectile == null || projectile.Profile == null || projectile.SourceUnit == null)
            return;

        if (_damageRules == null)
        {
            Debug.LogError("[Explosion] DamageRules not assigned in GameConfig!");
            return;
        }

        var explosiveData = projectile.Profile.BaseData as ExplosiveProjectileData;

        StartAnimation();

        ApplyDirectHitDamage(projectile, explosiveData, directHitGameObject);

        if (explosiveData == null || explosiveData.ExplosiveRange <= 0f)
            return;

        var allTargetsColliders = GetAllTargetsColliders(projectile, explosiveData);
        List<GameObject> targets = GetTargetList(allTargetsColliders, projectile, directHitGameObject);

        if (targets.Count == 0)
        {
            Debug.LogWarning("[Explosion] No valid targets after filtering.");
            return;
        }

        ApplyExplosiveDamage(projectile, explosiveData, targets);
    }

    private void ApplyExplosiveDamage(Projectile projectile, ExplosiveProjectileData explosiveData, List<GameObject> targets)
    {
        float explosiveRange = explosiveData.ExplosiveRange;
        float explosiveRangeSqr = explosiveRange * explosiveRange;

        foreach (var targetGo in targets)
        {
            Vector3 toTarget = targetGo.transform.position - projectile.transform.position;
            float sqrDistance = toTarget.sqrMagnitude;

            if (sqrDistance > explosiveRangeSqr)
                continue;

            IDamageable damageable = targetGo.GetComponent<IDamageable>();
            IKnockbackable knockbackable = targetGo.GetComponent<IKnockbackable>();

            if (damageable == null)
                continue;

            float distance = Mathf.Sqrt(sqrDistance);
            float coefficient = Mathf.Clamp01((explosiveRange - distance) / explosiveRange);

            float finalDamage = explosiveData.MinDamage +
                (explosiveData.MaxDamage - explosiveData.MinDamage) * coefficient;

            float totalDamage = projectile.SourceUnit.CalculateTotalDamage() + finalDamage;
            damageable.TryApplyDamage(totalDamage);

            if (knockbackable != null && toTarget.sqrMagnitude > 0.001f)
                knockbackable.Knockback(toTarget.normalized);
        }
    }

    private void ApplyDirectHitDamage(Projectile projectile, ExplosiveProjectileData explosiveData, GameObject directHitGameObject = null)
    {
        if (directHitGameObject != null)
        {
            var directUnit = directHitGameObject.GetComponent<ITargetInfo>();

            if (directUnit != null && _damageRules.CanDamage(projectile.SourceUnit.Type, directUnit.Type))
            {
                IDamageable damageable = directHitGameObject.GetComponent<IDamageable>();
                IKnockbackable knockbackable = directHitGameObject.GetComponent<IKnockbackable>();

                if (damageable != null)
                {
                    float baseDamage = projectile.SourceUnit.CalculateTotalDamage();
                    float projectileDamage = explosiveData != null ? explosiveData.MaxDamage : projectile.Profile.BaseData.Damage;

                    damageable.TryApplyDamage(baseDamage + projectileDamage);
                }

                if (knockbackable != null)
                {
                    Vector3 toCollider = directHitGameObject.transform.position - projectile.transform.position;

                    if (toCollider.sqrMagnitude > 0.001f)
                        knockbackable.Knockback(toCollider.normalized);
                }
            }
        }
    }

    private List<GameObject> GetTargetList(List<GameObject> allTargetsColliders, Projectile projectile, GameObject directHitGameObject = null)
    {
        List<GameObject> targets = new List<GameObject>();

        foreach (var collider in allTargetsColliders)
        {
            var targetGo = collider;
            if (targetGo == null) continue;

            var unit = targetGo.GetComponent<ITargetInfo>();

            if (unit == null || unit.Type == default) continue;

            if (!_damageRules.CanDamage(projectile.SourceUnit.Type, unit.Type))
                continue;

            if (!targets.Contains(targetGo))
            {
                if (directHitGameObject != null && directHitGameObject == targetGo)
                    continue;

                targets.Add(targetGo);
            }
        }
        return targets;
    }

    private List<GameObject> GetAllTargetsColliders(Projectile projectile, ExplosiveProjectileData explosiveData)
    {
        return AttackHitChecker.GetAllTargetsInRange(
            projectile.transform,
            _damageRules,
            projectile.SourceUnit.Type,
            explosiveData.ExplosiveRange);
    }

    public void StartAnimation()
    {
        if (_animator != null)
            _animator.SetTrigger("Hit");
    }

    public void CanselExplosion()
    {
        gameObject.SetActive(false);
    }

    public void OnCancelHitAnimation()
    {
        CanselExplosion();
        OnCanceled?.Invoke();
    }
}
