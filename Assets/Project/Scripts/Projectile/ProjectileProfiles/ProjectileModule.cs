using System;

[Serializable]
public abstract class ProjectileModule
{
    public abstract IProjectileRuntimeBehavior CreateBehavior(Projectile projectile);
}
