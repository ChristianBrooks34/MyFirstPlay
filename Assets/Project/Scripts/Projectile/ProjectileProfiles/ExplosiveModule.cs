using System;
using UnityEngine;

[Serializable]
public class ExplosiveModule : ProjectileModule
{
    public float MinDamage = 10f;
    public float MaxDamage = 25f;
    public float ExplosiveRange = 3f;
    public float MinForceExplosive = 5f;
    public float MaxForceExplosive = 10f;

    public override IProjectileRuntimeBehavior CreateBehavior(Projectile projectile)
    {
        return new ExplosiveBehavior(projectile, this);
    }

    private class ExplosiveBehavior : IProjectileRuntimeBehavior
    {
        private readonly Projectile _projectile;
        private readonly ExplosiveModule _config;

        public ExplosiveBehavior(Projectile projectile, ExplosiveModule config)
        {
            _projectile = projectile;
            _config = config;
        }

        public void Initialize() { }

        public void Update(float deltaTime) { }

        public void OnHit(GameObject hitTarget)
        {
            _projectile.ActiveExplosive(hitTarget, _config);
        }

        public void OnTimeExpired()
        {
            _projectile.ActiveExplosive(null, _config);
        }

        public void Dispose() { }
    }
}