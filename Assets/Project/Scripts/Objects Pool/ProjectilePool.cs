using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ProjectilePool
{
    private readonly IInstantiator _instantiator;
    private readonly ProjectileContainer _projectileContainer;

    private readonly Dictionary<GameObject, Queue<Projectile>> _poolByPrefab = new Dictionary<GameObject, Queue<Projectile>>();
    private readonly Dictionary<Projectile, GameObject> _instanceToPrefabMap = new Dictionary<Projectile, GameObject>();
    private readonly HashSet<Projectile> _activeProjectiles = new HashSet<Projectile>();

    public ProjectilePool(IInstantiator instantiator, ProjectileContainer projectileContainer)
    {
        _instantiator = instantiator;
        _projectileContainer = projectileContainer;
    }

    public Projectile GetProjectile(ProjectileProfile profile, Vector3 spawnPosition, Transform customParent = null)
    {
        if (profile == null || profile.Prefab == null)
        {
            Debug.LogError("[ProjectilePool] ProjectileProfile or Prefab is null!");
            return null;
        }

        GameObject prefab = profile.Prefab;

        if (!_poolByPrefab.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<Projectile>();
            _poolByPrefab[prefab] = queue;
        }

        Projectile projectile = null;

        while (queue.Count > 0 && projectile == null)
        {
            projectile = queue.Dequeue();
        }

        Transform parent = customParent != null ? customParent : _projectileContainer.transform;

        if (projectile == null)
        {
            GameObject instance = _instantiator.InstantiatePrefab(prefab, spawnPosition, Quaternion.identity, parent);
            instance.name = $"{prefab.name}_{Time.frameCount}";

            projectile = instance.GetComponent<Projectile>();
            if (projectile == null)
            {
                Debug.LogError($"[ProjectilePool] Prefab '{prefab.name}' does not contain a Projectile component!");
                UnityEngine.Object.Destroy(instance);
                return null;
            }

            _instanceToPrefabMap[projectile] = prefab;
        }
        else
        {
            projectile.transform.SetParent(parent);
        }

        projectile.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
        projectile.RecycleActivate();
        _activeProjectiles.Add(projectile);

        return projectile;
    }

    public void ReturnProjectile(Projectile projectile)
    {
        if (projectile == null || projectile.gameObject == null)
        {
            Debug.LogWarning("[ProjectilePool] Attempted to return a destroyed projectile to the pool!");
            return;
        }

        if (!_activeProjectiles.Remove(projectile))
        {
            return;
        }

        projectile.RecycleDeactivate();

        if (_instanceToPrefabMap.TryGetValue(projectile, out var prefab) && _poolByPrefab.TryGetValue(prefab, out var queue))
        {
            queue.Enqueue(projectile);
        }
        else
        {
            Debug.LogWarning($"[ProjectilePool] Unknown prefab origin for '{projectile.name}', destroying object.");
            UnityEngine.Object.Destroy(projectile.gameObject);
        }
    }

    public void ClearPool()
    {
        foreach (var queue in _poolByPrefab.Values)
        {
            while (queue.Count > 0)
            {
                var projectile = queue.Dequeue();
                if (projectile != null && projectile.gameObject != null)
                {
                    UnityEngine.Object.Destroy(projectile.gameObject);
                }
            }
        }

        foreach (var active in _activeProjectiles)
        {
            if (active != null && active.gameObject != null)
            {
                UnityEngine.Object.Destroy(active.gameObject);
            }
        }

        _poolByPrefab.Clear();
        _instanceToPrefabMap.Clear();
        _activeProjectiles.Clear();
    }

    public void Dispose()
    {
        ClearPool();
    }
}