using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Rendering.MapRenderers;
using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.Contries;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States;
using LiesAtWar.Models.Industries;
using LiesAtWar.Models.Industries.FactoryTypes;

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

        var cidade = new City("DANC", "Danzig", "DAN",
            new[] { map.Get(1071, 598)! }, basePopulation: 400_000);

        var estado = new AdminState("DANS", "Danzig", "DAN",
            cities: new[] { cidade });

        var danzig = new Country("DAN", "Cidade Livre de Danzig", "DAN",
            subStates: new State[] { estado });

        var estaleiros = new FactoryGroup("Estaleiros de Danzig");
        estaleiros.Attach(new Factory("Estaleiro 1", FactoryType.Dockyard));
        estaleiros.Attach(new Factory("Estaleiro 2", FactoryType.Dockyard));

        cidade.AddIndustry(estaleiros);
        cidade.AddIndustry(new Factory("Fábrica civil", FactoryType.Civil));

        Console.WriteLine(danzig);
    }
}