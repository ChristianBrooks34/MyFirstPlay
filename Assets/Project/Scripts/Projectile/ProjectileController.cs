using UnityEngine;
using Zenject;

public class ProjectileController : ITickable
{
    private readonly ProjectileContainer _projectileContainer;

    public ProjectileController(ProjectileContainer projectileContainer)
    {
        _projectileContainer = projectileContainer;
    }

    public void Tick()
    {
        var projectiles = _projectileContainer.Projectiles;
        float deltaTime = Time.deltaTime;

        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            var projectile = projectiles[i];
            if (projectile == null || !projectile.gameObject.activeSelf)
                continue;

            projectile.TickProjectile(deltaTime);
        }
    }
}

