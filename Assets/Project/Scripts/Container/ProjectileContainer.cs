using System.Collections.Generic;

public class ProjectileContainer : Container<Projectile>
{
    private readonly List<Projectile> _projectiles = new List<Projectile>();

    public IReadOnlyList<Projectile> Projectiles => _projectiles;

    public override void Add(Projectile projectile)
    {
        if (projectile != null && !_projectiles.Contains(projectile))
        {
            _projectiles.Add(projectile);
        }
    }

    public override void Remove(Projectile projectile)
    {
        _projectiles.Remove(projectile);
    }
}
