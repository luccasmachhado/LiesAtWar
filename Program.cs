using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Rendering.MapRenderers;

namespace LiesAtWar;

class Program
{
    static void Main(string[] args)
    {
        string geoJsonPath = args.Length > 0
            ? args[0]
            : Path.Combine(AppContext.BaseDirectory, "Data", "europe.geojson");

        if (!File.Exists(geoJsonPath))
        {
            Console.Error.WriteLine($"Arquivo GeoJSON não encontrado: {geoJsonPath}");
            return;
        }

        WorldMap map = MapGenerator.Generate(geoJsonPath);

        Directory.CreateDirectory("output");
        MapRenderer.SavePng(map, Path.Combine("output", "biomas.png"));
        MapRenderer.SavePng(map, Path.Combine("output", "regioes.png"), showRegions: true);

        int land = map.Provinces.Count(p => p.IsLand);
        Console.WriteLine($"Províncias: {map.Width * map.Height} ({land} em terra)");
        Console.WriteLine($"Regiões: {map.Regions.Count}");
        Console.WriteLine($"Imagens em: {Path.GetFullPath("output")}");
    }
}