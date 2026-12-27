using System.Text.Json;
using LiesAtWar.Models.Map.Biomes;
using LiesAtWar.Models.Map.BiomeAreas;
using LiesAtWar.Models.Map.WorldMaps;

namespace LiesAtWar.Models.Map.MapGenerators;

public static class MapGenerator
{
    private const int Width = 1920, Height = 1080;
    private const double EarthRadiusKm = 6371.0;
    private const double CenterLat = 52.0, CenterLon = 10.0; // centro do EPSG:3035

    public static WorldMap Generate(string geoJsonPath) =>
        GenerateFromJson(File.ReadAllText(geoJsonPath));

    // Recebe o conteúdo do GeoJSON: no Godot, o arquivo é lido de res://.
    public static WorldMap GenerateFromJson(string json)
    {
        bool[,] land = Rasterize(ReadRings(json));

        Biome[,] biomes = Paint(land);

        return new WorldMap(Width, Height, (x, y) => biomes[x, y]);
    }

    // A ordem importa: cada camada pinta por cima das anteriores.
    private static Biome[,] Paint(bool[,] land)
    {
        var biomes = new Biome[Width, Height];

        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                biomes[x, y] = land[x, y] ? Biome.Flat : Biome.Sea;

        PaintLayer(biomes, Biome.Forest, BiomeArea.Forests);
        PaintLayer(biomes, Biome.Hill, BiomeArea.Hills);
        PaintLayer(biomes, Biome.Desert, BiomeArea.Deserts);
        PaintLayer(biomes, Biome.Hill, BiomeArea.Mountains, radiusFactor: 1.9); // contrafortes
        PaintLayer(biomes, Biome.Swamp, BiomeArea.Swamps);
        PaintLayer(biomes, Biome.Mountain, BiomeArea.Mountains);
        PaintLayer(biomes, Biome.Urban, BiomeArea.Cities, distortion: 0);

        return biomes;
    }

    private static void PaintLayer(
        Biome[,] biomes,
        Biome biome,
        (double RadiusKm, (double Lon, double Lat)[] Points)[] areas,
        double radiusFactor = 1,
        double distortion = 8) // deslocamento da borda, em províncias
    {
        foreach (var area in areas)
        {
            double radius = area.RadiusKm * radiusFactor / WorldMap.CellSizeKm;
            var points = area.Points.Select(p => Project(p.Lon, p.Lat)).ToArray();
            double margin = radius + distortion;

            // Só percorre o retângulo que envolve a área.
            int minX = Math.Max(0, (int)(points.Min(p => p.X) - margin));
            int maxX = Math.Min(Width - 1, (int)(points.Max(p => p.X) + margin) + 1);
            int minY = Math.Max(0, (int)(points.Min(p => p.Y) - margin));
            int maxY = Math.Min(Height - 1, (int)(points.Max(p => p.Y) + margin) + 1);

            for (int x = minX; x <= maxX; x++)
                for (int y = minY; y <= maxY; y++)
                {
                    if (biomes[x, y] == Biome.Sea) continue;

                    var position = (x + 0.5 + Noise(x, y, 1) * distortion,
                                    y + 0.5 + Noise(x, y, 2) * distortion);

                    for (int i = 0; i < Math.Max(1, points.Length - 1); i++)
                        if (Distance(position, points[i], points[Math.Min(i + 1, points.Length - 1)]) <= radius)
                        {
                            biomes[x, y] = biome;
                            break;
                        }
                }
        }
    }

    // Ruído suave e determinístico entre -1 e 1, para as bordas não ficarem retas.
    private static double Noise(int x, int y, int seed, int size = 12)
    {
        int cx = x / size, cy = y / size;
        double fx = (double)(x % size) / size, fy = (double)(y % size) / size;

        double top = Hash(cx, cy, seed) * (1 - fx) + Hash(cx + 1, cy, seed) * fx;
        double bottom = Hash(cx, cy + 1, seed) * (1 - fx) + Hash(cx + 1, cy + 1, seed) * fx;
        return top * (1 - fy) + bottom * fy;
    }

    private static double Hash(int x, int y, int seed)
    {
        uint h = unchecked((uint)(x * 374761393 + y * 668265263 + seed * 1442695041));
        h = unchecked((h ^ (h >> 13)) * 1274126177u);
        return (h ^ (h >> 16)) / (double)uint.MaxValue * 2 - 1;
    }

    // Longitude/latitude -> coordenadas da grade (Lambert azimutal de área igual, esférica).
    public static (double X, double Y) Project(double lon, double lat)
    {
        double phi = lat * Math.PI / 180, phi0 = CenterLat * Math.PI / 180;
        double delta = (lon - CenterLon) * Math.PI / 180;

        double cos = Math.Sin(phi0) * Math.Sin(phi) + Math.Cos(phi0) * Math.Cos(phi) * Math.Cos(delta);
        double k = Math.Sqrt(2 / Math.Max(1 + cos, 1e-9));
        double scale = EarthRadiusKm * k / WorldMap.CellSizeKm;

        return (scale * Math.Cos(phi) * Math.Sin(delta) + Width / 2.0,
                scale * (Math.Cos(phi0) * Math.Sin(phi) - Math.Sin(phi0) * Math.Cos(phi) * Math.Cos(delta))
                    + Height / 2.0);
    }

    // Lê todos os contornos (Polygon e MultiPolygon), já projetados.
    private static List<(double X, double Y)[]> ReadRings(string json)
    {
        using var document = JsonDocument.Parse(json);
        var rings = new List<(double X, double Y)[]>();

        foreach (var feature in document.RootElement.GetProperty("features").EnumerateArray())
        {
            var geometry = feature.GetProperty("geometry");
            var coordinates = geometry.GetProperty("coordinates");

            var polygons = geometry.GetProperty("type").GetString() == "MultiPolygon"
                ? coordinates.EnumerateArray().ToArray()
                : new[] { coordinates };

            foreach (var polygon in polygons)
                foreach (var ring in polygon.EnumerateArray())
                    rings.Add(ring.EnumerateArray()
                        .Select(p => Project(p[0].GetDouble(), p[1].GetDouble()))
                        .ToArray());
        }

        return rings;
    }

    // Preenchimento por linhas: entre cada par de cruzamentos com o litoral há terra.
    private static bool[,] Rasterize(List<(double X, double Y)[]> rings)
    {
        var land = new bool[Width, Height];

        for (int y = 0; y < Height; y++)
        {
            double center = y + 0.5;
            var crossings = new List<double>();

            foreach (var ring in rings)
                for (int i = 0; i < ring.Length; i++)
                {
                    var a = ring[i];
                    var b = ring[(i + 1) % ring.Length];
                    if ((a.Y <= center) != (b.Y <= center))
                        crossings.Add(a.X + (center - a.Y) / (b.Y - a.Y) * (b.X - a.X));
                }

            crossings.Sort();

            for (int i = 0; i + 1 < crossings.Count; i += 2)
            {
                int first = (int)Math.Ceiling(Math.Clamp(crossings[i] - 0.5, 0, Width));
                int end = (int)Math.Ceiling(Math.Clamp(crossings[i + 1] - 0.5, 0, Width));
                for (int x = first; x < end; x++) land[x, y] = true;
            }
        }

        return land;
    }

    private static double Distance((double X, double Y) p, (double X, double Y) a, (double X, double Y) b)
    {
        double dx = b.X - a.X, dy = b.Y - a.Y;
        double length = dx * dx + dy * dy;
        double t = length == 0 ? 0 : Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / length, 0, 1);
        double ex = p.X - (a.X + t * dx), ey = p.Y - (a.Y + t * dy);
        return Math.Sqrt(ex * ex + ey * ey);
    }
}
