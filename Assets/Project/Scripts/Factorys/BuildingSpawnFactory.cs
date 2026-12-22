using UnityEngine;
using Zenject;


public class BuildingSpawnFactory
{
    private readonly DiContainer _container;
    private readonly TileOccupancyMap _tileOccupancyMap;

    public BuildingSpawnFactory(DiContainer container, TileOccupancyMap tileOccupancyMap)
    {
        _container = container;
        _tileOccupancyMap = tileOccupancyMap;
    }

    public TurretBuilding SpawnTurretBuilding(
        TurretBuildingProfile turretProfile, Vector3Int position, Transform parentForTurret, Transform parentForTurretHealthBar)
    {
        if (turretProfile == null)
        {
            Debug.LogError("[BuildingSpawnFactory] Failed to spawn turret: TurretBuildingProfile is null!");
            return null;
        }

        if (turretProfile.Prefab == null)
        {
            Debug.LogError($"[BuildingSpawnFactory] Failed to spawn turret '{turretProfile.name}': Prefab is not assigned in TurretBuildingProfile!");
            return null;
        }

        if (turretProfile.HealthBarPrefab == null)
        {
            Debug.LogError($"[BuildingSpawnFactory] Failed to spawn turret '{turretProfile.name}': HealthBarPrefab is not assigned in TurretBuildingProfile!");
            return null;
        }
        
        var go = _container.InstantiatePrefab(turretProfile.Prefab, position, Quaternion.identity, parentForTurret);
        var go2 = _container.InstantiatePrefab(turretProfile.HealthBarPrefab, position, Quaternion.identity, parentForTurretHealthBar);

        go.name = "Turret " + Time.frameCount;

        var turret = go.GetComponentInChildren<TurretBuilding>();
        var healthBar = go2.GetComponentInChildren<HealthBar>();

        go2.transform.localScale = Vector3.one;
        healthBar.transform.localScale = Vector3.one * 150;

        turret.EnemyContext = go;
        turret.HealthBar = healthBar;

        turret.Initialize(turretProfile);

        healthBar.DisplayPoint = turret.HealthBarDisplayPoint;

        return turret;
    }

    public bool ConfirmBuildingPlacement(Building building, Vector3Int positionInTilemap)
    {
        var buildingData = building.Profile.GetBaseData() as BuildingData;
        if (buildingData == null || !_tileOccupancyMap.OccupyArea(positionInTilemap, buildingData.Size))
        {
            return false;
        }

        return true;
    }
}

