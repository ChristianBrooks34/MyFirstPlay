using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class AttackHitChecker
{
    public static List<GameObject> GetFrontTargetsInAttackRange(Transform center, DamageRules damageRules, EntityType attackerType, 
        float radiusAttack)
    {
        List<GameObject> targets = new List<GameObject>();
        var colliders = Physics2D.OverlapCircleAll(center.position, radiusAttack);

        foreach (var collider in colliders)
        {
            if (!CanDamageCollider(collider, damageRules, attackerType))
                continue;

            var enemyDir = collider.transform.position - center.position;
            if (Vector3.Dot(enemyDir.normalized, center.localScale) > 0)
            {
                targets.Add(collider.gameObject);
            }
        }

        return targets;
    }

    public static List<GameObject> GetAllTargetsInRange(Transform center, DamageRules damageRules, EntityType attackerType, 
        float radiusAttack)
    {
        List<GameObject> targets = new List<GameObject>();
        var colliders = Physics2D.OverlapCircleAll(center.position, radiusAttack);

        foreach (var collider in colliders)
        {
            if (CanDamageCollider(collider, damageRules, attackerType))
            {
                targets.Add(collider.gameObject);
            }
        }

        return targets;
    }

    private static bool CanDamageCollider(Collider2D collider, DamageRules damageRules, EntityType attackerType)
    {
        if (collider.TryGetComponent<ITargetInfo>(out var targetEntity))
        {
            return damageRules.CanDamage(attackerType, targetEntity.Type);
        }

        return false;
    }
}
