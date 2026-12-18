using UnityEngine;

public class SpawnPositionResolver
{
    private readonly CursorTileLocator _cursorTileLocator;
    private readonly TileOccupancyMap _tileOccupancyMap;

    public SpawnPositionResolver(CursorTileLocator cursorTileLocator, TileOccupancyMap tileOccupancyMap)
    {
        _cursorTileLocator = cursorTileLocator;
        _tileOccupancyMap = tileOccupancyMap;
    }

    public bool TryGetValidSpawnPosition(out Vector3 spawnPosition)
    {
        const int maxAttempts = 50;

        for (int i = 0; i < maxAttempts; i++)
        {
            if (!RandomPointGenerator.TryGetRandomPointOutsideCameraOnTile(_cursorTileLocator.Tilemap, out Vector3 randomPoint))
                continue;

            Vector3Int tilePos = _cursorTileLocator.GetTilePosition(randomPoint);

            if (_cursorTileLocator.HasTileAtWorldPosition(randomPoint) &&
                _tileOccupancyMap.IsCellFree(tilePos))
            {
                spawnPosition = randomPoint;
                return true;
            }
        }

        spawnPosition = Vector3.zero;
        return false;
    }

    public bool TryGetValidBuildingSpawnPosition(IBuildingEnemy buildingEnemy, out Vector3 spawnPosition, Vector3 playerPosition)
    {
        const int maxAttempts = 120;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            if (!RandomPointGenerator.TryGetRandomPointOutsideCameraOnTile(_cursorTileLocator.Tilemap, out Vector3 randomPoint))
                continue;

            Vector3Int tilePos = _cursorTileLocator.GetTilePosition(randomPoint);

            if (_cursorTileLocator.HasTileAtWorldPosition(randomPoint) &&
                _tileOccupancyMap.IsAreaFree(tilePos, buildingEnemy.Size) &&
                _tileOccupancyMap.OccupyArea(tilePos, buildingEnemy.Size))
            {
                spawnPosition = randomPoint;
                return true;
            }
        }

        spawnPosition = Vector3.zero;
        return false;
    }
}
