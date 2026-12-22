using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Projectile/Explosive Projectile")]
public class ExplosiveProjectileProfile : BaseProfile<ExplosiveProjectileData>
{
    [SerializeField] private ExplosiveProjectileData _projectileData;
    public GameObject Prefab;

    public override ExplosiveProjectileData BaseData
    {
        get => _projectileData;
        set
        {
            if (value == null) return;
            _projectileData = value;
        }
    }
}

[Serializable]
public class ExplosiveProjectileData : ProjectileData
{
    [Header("Explosion Settings")]
    public float MinDamage;
    public float MaxDamage;
    public float ExplosiveRange;
    public float MinForceExplosive;
    public float MaxForceExplosive;
}

