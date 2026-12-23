using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Projectile/Projectile Profile")]
public class ProjectileProfile : BaseProfile<ProjectileData>
{
    public GameObject Prefab;
}


[Serializable]
public class ProjectileData : BaseData
{
    public float Damage;
    public float Speed;
    public float TimeLiveInSeconds;
    public AnimationCurve VerticalMovementCurve;
    [SerializeReference] public List<ProjectileModule> ProjectileModules = new List<ProjectileModule>();
}
