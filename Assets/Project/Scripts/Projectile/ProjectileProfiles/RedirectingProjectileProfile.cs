using System;
using UnityEngine;

[Serializable]
public class RedirectingProjectileData : ProjectileData
{
    public float HomingDuration = 0.5f;
    public float HomingDelay = 0.1f;
}

[CreateAssetMenu(menuName = "Projectile/Redirecting Projectile")]
public class RedirectingProjectileProfile : ProjectileProfile
{
    [SerializeField] private RedirectingProjectileData _redirectingData;

    public RedirectingProjectileData RedirectingData
    {
        get => _redirectingData;
        set
        {
            if (value == null) return;
            _redirectingData = value;
            BaseData = value;
        }
    }

    public override ProjectileData BaseData
    {
        get => _redirectingData;
        set
        {
            if (value is RedirectingProjectileData redirectingData)
            {
                _redirectingData = redirectingData;
            }
        }
    }
}
