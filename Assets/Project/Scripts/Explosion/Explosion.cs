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

    public void Explosive(Projectile projectile, GameObject directHitGameObject = null, ExplosiveModule explosiveModule = null)
    {
        if (projectile == null || projectile.BaseData == null || projectile.SourceUnit == null)
            return;

        if (_damageRules == null)
        {
            Debug.LogError("[Explosion] DamageRules not assigned in GameConfig!");
            return;
        }

        StartAnimation();

        ApplyDirectHitDamage(projectile, explosiveModule, directHitGameObject);

        if (explosiveModule == null || explosiveModule.ExplosiveRange <= 0f)
            return;

        var allTargetsColliders = GetAllTargetsColliders(projectile, explosiveModule);
        List<GameObject> targets = GetTargetList(allTargetsColliders, projectile, directHitGameObject);

        if (targets.Count == 0)
            return;

        ApplyExplosiveDamage(projectile, explosiveModule, targets);
    }

    private void ApplyExplosiveDamage(Projectile projectile, ExplosiveModule explosiveModule, List<GameObject> targets)
    {
        float explosiveRange = explosiveModule.ExplosiveRange;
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

            float finalDamage = explosiveModule.MinDamage +
                (explosiveModule.MaxDamage - explosiveModule.MinDamage) * coefficient;

            float totalDamage = projectile.SourceUnit.CalculateTotalDamage() + finalDamage;
            damageable.TryApplyDamage(totalDamage);

            if (knockbackable != null && toTarget.sqrMagnitude > 0.001f)
                knockbackable.Knockback(toTarget.normalized);
        }
    }

    private void ApplyDirectHitDamage(Projectile projectile, ExplosiveModule explosiveModule, GameObject directHitGameObject = null)
    {
        if (directHitGameObject != null)
        {
            var directUnit = directHitGameObject.GetComponent<ITargetInfo>();

            Debug.LogError($"2 directUnit != null && _damageRules.CanDamage(projectile.SourceUnit.Type, directUnit.Type)"
             + $"{directUnit != null && _damageRules.CanDamage(projectile.SourceUnit.Type, directUnit.Type)}");

            if (directUnit != null && _damageRules.CanDamage(projectile.SourceUnit.Type, directUnit.Type))
            {
                IDamageable damageable = directHitGameObject.GetComponent<IDamageable>();
                IKnockbackable knockbackable = directHitGameObject.GetComponent<IKnockbackable>();

                if (damageable != null)
                {
                    float baseDamage = projectile.SourceUnit.CalculateTotalDamage();
                    float projectileDamage = explosiveModule != null ? explosiveModule.MaxDamage : projectile.BaseData.Damage;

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
        Debug.LogError(1);
        foreach (var collider in allTargetsColliders)
        {
            var targetGo = collider;
            if (targetGo == null) continue;

            var unit = targetGo.GetComponent<ITargetInfo>();

            if (unit == null || unit.Type == default) continue;

            Debug.LogError($"12 !_damageRules.CanDamage(projectile.SourceUnit.Type, unit.Type) = {!_damageRules.CanDamage(projectile.SourceUnit.Type, unit.Type)}");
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

    private List<GameObject> GetAllTargetsColliders(Projectile projectile, ExplosiveModule explosiveModule)
    {
        return AttackHitChecker.GetAllTargetsInRange(
            projectile.transform,
            _damageRules,
            projectile.SourceUnit.Type,
            explosiveModule.ExplosiveRange);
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
