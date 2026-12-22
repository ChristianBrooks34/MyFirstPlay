using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Projectile/Standard Projectile")]
public class ProjectileProfile : BaseProfile<ProjectileData>
{
    [SerializeField] private ProjectileData _projectileData;
    public GameObject Prefab;

    public override ProjectileData BaseData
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
public class ProjectileData : BaseData
{
    public float Damage;
    public float Speed;
    public float TimeLiveInSeconds;
    public AnimationCurve VerticalMovementCurve;
}
