using System;
using UnityEngine;
using Zenject;

public class SpawnPositionResolver
{
    private readonly CursorTileLocator _cursorTileLocator;
    private readonly TileOccupancyMap _tileOccupancyMap;

    public SpawnPositionResolver(CursorTileLocator cursorTileLocator, TileOccupancyMap tileOccupancyMap)
    {
        _cursorTileLocator = cursorTileLocator;
        _tileOccupancyMap = tileOccupancyMap;
    }
    
    public bool TryGetValidSpawnPosition(out Vector3 spawnPosition, Vector3 playerPosition)
    {
        const int maxAttempts = 50;

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 randomPoint = RandomPointGenerator.GetRandomPointOutsideCameraOnTile(_cursorTileLocator.Tilemap);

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
        const int maxAttempts = 100;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 randomPoint = RandomPointGenerator.GetRandomPointOnTilemapAdaptive(
                _cursorTileLocator.Tilemap, Camera.main, playerPosition);

            Vector3Int tilePos = _cursorTileLocator.GetTilePosition(randomPoint);

            if (_tileOccupancyMap.IsAreaFree(tilePos, buildingEnemy.Size) &&
                _tileOccupancyMap.OccupyArea(tilePos, buildingEnemy.Size))
            {
                spawnPosition = randomPoint;
                return true;
            }
        }

        if (TryGetValidSpawnPosition(out spawnPosition, playerPosition))
        {
            return true;
        }

        const int fallbackAttempts = 20;
        for (int fallbackAttempt = 0; fallbackAttempt < fallbackAttempts; fallbackAttempt++)
        {
            Vector3 fallbackPoint = RandomPointGenerator.GetRandomPointOnTilemapAdaptive(
                _cursorTileLocator.Tilemap, Camera.main, playerPosition);

            Vector3Int fallbackTilePos = _cursorTileLocator.GetTilePosition(fallbackPoint);

            if (_cursorTileLocator.HasTileAtWorldPosition(fallbackPoint) &&
                _tileOccupancyMap.IsAreaFree(fallbackTilePos, buildingEnemy.Size) &&
                _tileOccupancyMap.OccupyArea(fallbackTilePos, buildingEnemy.Size))
            {
                spawnPosition = fallbackPoint;
                return true;
            }
        }

        Vector3Int playerTilePos = _cursorTileLocator.GetTilePosition(playerPosition);

        if (_tileOccupancyMap.IsAreaFree(playerTilePos, buildingEnemy.Size) &&
            _tileOccupancyMap.OccupyArea(playerTilePos, buildingEnemy.Size))
        {
            spawnPosition = playerPosition;
            return true;
        }

        spawnPosition = Vector3.zero;
        return false;
    }
}
