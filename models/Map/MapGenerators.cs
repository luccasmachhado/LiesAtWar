using System.Text.Json;
using LiesAtWar.Models.Map.Biomes;
using LiesAtWar.Models.Map.WorldMaps;

namespace LiesAtWar.Models.Map.MapGenerators;

public static class MapGenerator
{
    private const int Width = 1920  , Height = 1080;
    private const double EarthRadiusKm = 6371.0;
    private const double CenterLat = 52.0, CenterLon = 10.0; // centro do EPSG:3035

    // Cordilheiras aproximadas, desenhadas à mão: raio em km e pontos (lon, lat).
    private static readonly (double RadiusKm, (double Lon, double Lat)[] Points)[] Mountains =
    {
        (70, new[] { (6.5, 44.5), (7.5, 46.0), (10.5, 46.6), (14.5, 47.2) }),                // Alpes
        (35, new[] { (-1.5, 43.0), (2.5, 42.5) }),                                           // Pirineus
        (50, new[] { (18.5, 49.3), (24.0, 48.5), (26.5, 46.0), (22.5, 45.3) }),              // Cárpatos
        (60, new[] { (38.0, 44.3), (43.0, 43.0), (48.5, 41.0) }),                            // Cáucaso
        (80, new[] { (7.0, 60.5), (13.0, 63.0), (18.0, 68.0) }),                             // Escandinávia
        (35, new[] { (9.0, 44.5), (13.5, 42.3), (16.0, 39.5) }),                             // Apeninos
        (60, new[] { (16.0, 44.5), (20.0, 42.5), (21.5, 39.5) })                             // Bálcãs
    };

    public static WorldMap Generate(string geoJsonPath)
    {
        bool[,] land = Rasterize(ReadRings(geoJsonPath));

        var ranges = Mountains
            .Select(m => (Radius: m.RadiusKm / WorldMap.CellSizeKm,
                          Points: m.Points.Select(p => Project(p.Lon, p.Lat)).ToArray()))
            .ToArray();

        return new WorldMap(Width, Height, (x, y) =>
        {
            if (!land[x, y]) return Biome.Sea;

            foreach (var range in ranges)
                for (int i = 0; i + 1 < range.Points.Length; i++)
                    if (Distance((x + 0.5, y + 0.5), range.Points[i], range.Points[i + 1]) <= range.Radius)
                        return Biome.Mountain;

            return Biome.Flat;
        });
    }

    // Longitude/latitude -> coordenadas da grade (Lambert azimutal de área igual, esférica).
    private static (double X, double Y) Project(double lon, double lat)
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
    private static List<(double X, double Y)[]> ReadRings(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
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
        double t = Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / (dx * dx + dy * dy), 0, 1);
        double ex = p.X - (a.X + t * dx), ey = p.Y - (a.Y + t * dy);
        return Math.Sqrt(ex * ex + ey * ey);
    }
}
