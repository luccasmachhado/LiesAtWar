using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.Regions;
using LiesAtWar.Models.Map.Biomes;

namespace LiesAtWar.Models.Map.WorldMaps;

public class WorldMap
{
    public const double CellSizeKm = 10;

    private readonly Province[,] _grid;
    private readonly Dictionary<int, Region> _regions = new();

    public int Width { get; }
    public int Height { get; }
    public IReadOnlyDictionary<int, Region> Regions => _regions;

    public WorldMap(int width, int height, Func<int, int, Biome> biomeAt, int regionSize = 5)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(regionSize);

        Width = width;
        Height = height;
        _grid = new Province[width, height];

        int regionColumns = (width + regionSize - 1) / regionSize;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var province = new Province(x, y, biomeAt(x, y))
                {
                    RegionId = (y / regionSize) * regionColumns + (x / regionSize)
                };
                _grid[x, y] = province;

                if (!province.IsLand) continue;

                if (!_regions.TryGetValue(province.RegionId, out var region))
                {
                    region = new Region(province.RegionId);
                    _regions.Add(region.Id, region);
                }
                region.Add(province);
            }
        }
    }

    public IEnumerable<Province> Provinces => _grid.Cast<Province>();

    public Province? Get(int x, int y) =>
        x >= 0 && y >= 0 && x < Width && y < Height ? _grid[x, y] : null;
        
    public IEnumerable<(Province Province, double DistanceKm)> Neighbors(Province province)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                var neighbor = Get(province.X + dx, province.Y + dy);
                if (neighbor is null) continue;

                double distance = dx != 0 && dy != 0 ? CellSizeKm * Math.Sqrt(2) : CellSizeKm;
                yield return (neighbor, distance);
            }
        }
    }
}
