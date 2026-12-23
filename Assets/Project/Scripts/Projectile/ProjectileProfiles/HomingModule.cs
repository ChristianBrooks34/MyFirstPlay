using System;
using UnityEngine;

[Serializable]
public class HomingModule : ProjectileModule
{
    public float HomingDelay = 0.1f;
    public float HomingDuration = 0.5f;

    public override IProjectileRuntimeBehavior CreateBehavior(Projectile projectile)
    {
        return new HomingBehavior(projectile, this);
    }

    private class HomingBehavior : IProjectileRuntimeBehavior
    {
        private readonly Projectile _projectile;
        private readonly HomingModule _config;

        private float _timer;
        private bool _isStarted;
        private bool _isActive;

        public HomingBehavior(Projectile projectile, HomingModule config)
        {
            _projectile = projectile;
            _config = config;
        }

        public void Initialize()
        {
            _timer = 0f;
            _isStarted = false;
            _isActive = true;
        }

        public void Update(float deltaTime)
        {
            if (!_isActive || _projectile.Target == null || _projectile.Target.IsDead || _projectile.IsExplosion)
                return;

            _timer += deltaTime;

            if (!_isStarted)
            {
                if (_timer >= _config.HomingDelay)
                {
                    _isStarted = true;
                    _timer = 0f;
                }
                return;
            }

            if (_timer >= _config.HomingDuration)
            {
                _isActive = false;
                return;
            }

            Vector3 toTarget = (_projectile.Target.transform.position - _projectile.transform.position).normalized;
            float turnSpeed = _config.HomingDuration > 0f ? (1f / _config.HomingDuration) : 1f;
            Vector3 newDir = Vector3.Lerp(_projectile.Direction, toTarget, deltaTime * turnSpeed).normalized;

            _projectile.UpdateDirection(newDir);
        }

        public void OnHit(GameObject hitTarget) { }

        public void OnTimeExpired() { }

        public void Dispose() { }
    }
}
