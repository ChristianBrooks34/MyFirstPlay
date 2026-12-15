using UnityEngine;
using UnityEngine.Tilemaps;

public static class AdaptiveSpawnZoneAnalyzer
{
    public static SpawnZone GetAdaptiveSpawnZone(Tilemap tilemap, Camera camera, Vector3 playerPosition)
    {
        var corners = GetCameraCorners(camera);
        bool[] hasTileInCorner = new bool[4];

        for (int i = 0; i < 4; i++)
        {
            hasTileInCorner[i] = HasTileAtPosition(tilemap, corners[i]);
        }

        BoundsInt tilemapBounds = tilemap.cellBounds;
        int xMin = tilemapBounds.min.x;
        int xMax = tilemapBounds.max.x;
        int yMin = tilemapBounds.min.y;
        int yMax = tilemapBounds.max.y;

        Vector3Int playerTilePos = tilemap.WorldToCell(playerPosition);

        int spawnXMin = xMin, spawnXMax = xMax;
        int spawnYMin = yMin, spawnYMax = yMax;

        if (!hasTileInCorner[0] && !hasTileInCorner[1])
        {
            spawnYMin = playerTilePos.y;
        }
        if (!hasTileInCorner[2] && !hasTileInCorner[3])
        {
            spawnYMax = playerTilePos.y;
        }
        if (!hasTileInCorner[0] && !hasTileInCorner[2])
        {
            spawnXMin = playerTilePos.x;
        }
        if (!hasTileInCorner[1] && !hasTileInCorner[3])
        {
            spawnXMax = playerTilePos.x;
        }

        return new SpawnZone
        {
            XMin = spawnXMin,
            XMax = spawnXMax,
            YMin = spawnYMin,
            YMax = spawnYMax
        };
    }

    private static Vector3[] GetCameraCorners(Camera camera)
    {
        float height = camera.orthographicSize;
        float width = height * camera.aspect;
        Vector3 center = camera.transform.position;

        return new[]
        {
            center + new Vector3(-width, -height, 0),
            center + new Vector3(width, -height, 0),
            center + new Vector3(-width, height, 0), 
            center + new Vector3(width, height, 0)
        };
    }

    private static bool HasTileAtPosition(Tilemap tilemap, Vector3 worldPos)
    {
        Vector3Int cellPos = tilemap.WorldToCell(worldPos);
        return tilemap.HasTile(cellPos);
    }
}

public struct SpawnZone
{
    public int XMin, XMax, YMin, YMax;
}
