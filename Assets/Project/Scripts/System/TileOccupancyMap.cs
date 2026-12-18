using UnityEngine;
using UnityEngine.Tilemaps;

public class TileOccupancyMap
{
    private readonly Tilemap _tilemap;
    private bool[,] _grid;
    private int _width, _height;
    private int _xOffset, _yOffset;

    public TileOccupancyMap(Tilemap tilemap)
    {
        _tilemap = tilemap;
        Rebuild();
    }

    public void Rebuild()
    {
        _tilemap.CompressBounds();
        BoundsInt bounds = _tilemap.cellBounds;

        _xOffset = bounds.xMin;
        _yOffset = bounds.yMin;

        _width = Mathf.Max(0, bounds.size.x);
        _height = Mathf.Max(0, bounds.size.y);

        _grid = new bool[_width, _height];

        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                _grid[x, y] = true;
            }
        }

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);

                if (_tilemap.HasTile(cellPos))
                {
                    OccupyCell(cellPos, false);
                }
            }
        }
    }

    public bool IsCellFree(Vector3Int tilePos)
    {
        Vector2Int gridPos = WorldToGrid(tilePos);

        if (gridPos.x < 0 || gridPos.x >= _width || gridPos.y < 0 || gridPos.y >= _height)
            return false;

        return !_grid[gridPos.x, gridPos.y];
    }

    public void OccupyCell(Vector3Int tilePos, bool occupied = true)
    {
        Vector2Int gridPos = WorldToGrid(tilePos);

        if (gridPos.x >= 0 && gridPos.x < _width && gridPos.y >= 0 && gridPos.y < _height)
        {
            _grid[gridPos.x, gridPos.y] = occupied;
        }
    }

    public void FreeCell(int x, int y) => OccupyCell(new Vector3Int(x, y, 0), false);

    public bool IsAreaFree(Vector3Int positionInTilemap, Vector2Int size)
    {
        for (int y = 0; y < size.y; y++)
        {
            for (int x = 0; x < size.x; x++)
            {
                Vector3Int checkPos = new Vector3Int(
                    positionInTilemap.x - x,
                    positionInTilemap.y + y,
                    0
                );

                if (!IsCellFree(checkPos))
                    return false;
            }
        }
        return true;
    }

    public bool OccupyArea(Vector3Int positionInTilemap, Vector2Int size)
    {
        if (!IsAreaFree(positionInTilemap, size))
            return false;

        SetAreaOccupied(positionInTilemap, size, true);
        return true;
    }

    public void FreeArea(Vector3Int positionInTilemap, Vector2Int size)
    {
        SetAreaOccupied(positionInTilemap, size, false);
    }

    private void SetAreaOccupied(Vector3Int positionInTilemap, Vector2Int size, bool occupied)
    {
        for (int y = 0; y < size.y; y++)
        {
            for (int x = 0; x < size.x; x++)
            {
                Vector3Int cellPos = new Vector3Int(
                    positionInTilemap.x - x,
                    positionInTilemap.y + y,
                    0
                );

                OccupyCell(cellPos, occupied);
            }
        }
    }

    private Vector2Int WorldToGrid(Vector3Int tilePos)
    {
        return new Vector2Int(
            tilePos.x - _xOffset,
            tilePos.y - _yOffset
        );
    }
}
