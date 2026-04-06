using System.Collections.Generic;
using UnityEngine;

public enum TileType { Background, Path, Placeable }

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    public int Width { get; } = 16;
    public int Height { get; } = 10;

    private TileType[,] _grid;
    private bool[,] _occupied;

    // S-curve path: top row (y=8), right col (x=14), middle row (y=5), left col (x=1), bottom row (y=2)
    // Waypoints in world space (tile center = integer coords)
    private static readonly Vector2[] _waypoints = new Vector2[]
    {
        new Vector2(-1f, 8f),   // spawn (outside grid)
        new Vector2(14f, 8f),   // end of top horizontal
        new Vector2(14f, 5f),   // bottom of right vertical
        new Vector2(1f,  5f),   // end of middle horizontal
        new Vector2(1f,  2f),   // bottom of left vertical
        new Vector2(16f, 2f),   // past base (outside grid right)
    };

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        BuildGrid();
    }

    private void BuildGrid()
    {
        _grid = new TileType[Width, Height];
        _occupied = new bool[Width, Height];

        // Default: background
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                _grid[x, y] = TileType.Background;

        // Path tiles
        // Top horizontal: y=8, x=0..14
        for (int x = 0; x <= 14; x++) SetPath(x, 8);
        // Right vertical: x=14, y=5..8
        for (int y = 5; y <= 8; y++) SetPath(14, y);
        // Middle horizontal: y=5, x=1..14
        for (int x = 1; x <= 14; x++) SetPath(x, 5);
        // Left vertical: x=1, y=2..5
        for (int y = 2; y <= 5; y++) SetPath(1, y);
        // Bottom horizontal: y=2, x=1..15
        for (int x = 1; x <= 15; x++) SetPath(x, 2);

        // Placeable tiles: adjacent to path, not path, within bounds
        var pathCopy = new bool[Width, Height];
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                pathCopy[x, y] = _grid[x, y] == TileType.Path;

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                if (!pathCopy[x, y])
                    for (int d = 0; d < 4; d++)
                    {
                        int nx = x + dx[d], ny = y + dy[d];
                        if (nx >= 0 && nx < Width && ny >= 0 && ny < Height && pathCopy[nx, ny])
                        {
                            _grid[x, y] = TileType.Placeable;
                            break;
                        }
                    }
    }

    private void SetPath(int x, int y)
    {
        if (x >= 0 && x < Width && y >= 0 && y < Height)
            _grid[x, y] = TileType.Path;
    }

    public TileType GetTileType(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return TileType.Background;
        return _grid[x, y];
    }

    public TileType GetTileType(Vector2Int cell) => GetTileType(cell.x, cell.y);

    public bool IsPlaceable(Vector2Int cell)
    {
        if (cell.x < 0 || cell.x >= Width || cell.y < 0 || cell.y >= Height) return false;
        return _grid[cell.x, cell.y] == TileType.Placeable && !_occupied[cell.x, cell.y];
    }

    public void OccupyTile(Vector2Int cell)
    {
        if (cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height)
            _occupied[cell.x, cell.y] = true;
    }

    public Vector2[] GetWaypoints() => _waypoints;

    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        return new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.y));
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x, cell.y, 0f);
    }
}
