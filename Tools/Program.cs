using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Rendering.MapRenderers;
using LiesAtWar.Scenarios.PreWar;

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

        public static WorldMap Generate(string geoJsonPath) =>
            GenerateFromJson(File.ReadAllText(geoJsonPacth));

        public static WorldMap GenerateFromJson(string json)

        {
            bool[,] land = Rasterize(ReadRings(json));
        }    
        
        var countries = PreWarScenario.Load(map);

        Console.WriteLine("=== 1º de setembro de 1939 ===");
        foreach (var country in countries)
        {
            string party = country.Politics.RulingPartyCode!;
            Console.WriteLine($"{country} | {party}: {country.Politics.SupportOf(party):P0}");
        }

        Directory.CreateDirectory("output");
        MapRenderer.SavePng(map, Path.Combine("output", "contries.png"),
            pixelsPerProvince: 8, showCountries: true, showStates: true);
        MapRenderer.SavePng(map, Path.Combine("output", "biomas.png"), pixelsPerProvince: 8);
    }
}
