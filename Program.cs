using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.States;
using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.Contries;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.Industries;
using LiesAtWar.Models.Industries.FactoryTypes;
using LiesAtWar.Models.Policies.Parties;
using LiesAtWar.Models.Policies.Factions;
using LiesAtWar.Models.Policies.Leaders;
using LiesAtWar.Rendering.MapRenderers;
using LiesAtWar.Scenarios.PreWar.ThirdReich.ThirdReichTerritories;

namespace LiesAtWar;

// Cenário: Terceiro Reich em 1º de setembro de 1939 (aproximação para testes).
// Populações arredondadas; fábricas e apoio político são valores de jogo, não históricos.
class Program
{
    record CityData(string Code, string Name, int X, int Y, long Populacao,
        int Civis, int Militares, int Estaleiros, string Empresa);

    record RegionData(string Code, string Name, long Populacao, double ApoioNsdap, CityData[] Cidades);

    const string Protetorado = "PBM";

    static readonly RegionData[] Regioes =
    {
        new("BRA", "Brandemburgo e Berlim", 7_400_000, ApoioNsdap: 60, new CityData[]
        {
            new("BER", "Berlim", 1005, 552, 4_339_000, Civis: 8, Militares: 5, Estaleiros: 0, Empresa: "Siemens e Rheinmetall"),
        }),
        new("OPR", "Prússia Oriental e Memel", 2_600_000, ApoioNsdap: 65, new CityData[]
        {
            new("KON", "Königsberg", 1094, 610, 372_000, Civis: 2, Militares: 0, Estaleiros: 1, Empresa: ""),
            new("MEM", "Memel", 1098, 633, 41_000, Civis: 1, Militares: 0, Estaleiros: 0, Empresa: ""),
        }),
        new("POM", "Pomerânia", 2_400_000, ApoioNsdap: 65, new CityData[]
        {
            new("STE", "Stettin", 1020, 573, 383_000, Civis: 2, Militares: 0, Estaleiros: 2, Empresa: ""),
        }),
        new("SIL", "Silésia", 4_800_000, ApoioNsdap: 60, new CityData[]
        {
            new("BRE", "Breslau", 1057, 524, 630_000, Civis: 3, Militares: 2, Estaleiros: 0, Empresa: "FAMO"),
        }),
        new("SAX", "Saxônia-Anhalt", 4_100_000, ApoioNsdap: 60, new CityData[]
        {
            new("MAG", "Magdeburgo", 982, 543, 337_000, Civis: 2, Militares: 2, Estaleiros: 0, Empresa: "Krupp-Gruson"),
            new("HAL", "Halle e Leuna", 987, 528, 220_000, Civis: 3, Militares: 1, Estaleiros: 0, Empresa: "IG Farben Leuna"),
        }),
        new("SHH", "Schleswig-Holstein e Hamburgo", 3_300_000, ApoioNsdap: 60, new CityData[]
        {
            new("HAM", "Hamburgo", 959, 574, 1_712_000, Civis: 5, Militares: 1, Estaleiros: 4, Empresa: "Indústria bélica de Hamburgo"),
            new("KIE", "Kiel", 961, 591, 273_000, Civis: 1, Militares: 0, Estaleiros: 4, Empresa: ""),
        }),
        new("HAN", "Hanôver, Bremen e Brunsvique", 5_000_000, ApoioNsdap: 62, new CityData[]
        {
            new("HNV", "Hanôver", 956, 548, 471_000, Civis: 3, Militares: 2, Estaleiros: 0, Empresa: "Hanomag"),
            new("BRM", "Bremen", 943, 564, 354_000, Civis: 2, Militares: 0, Estaleiros: 3, Empresa: ""),
            new("WIL", "Wilhelmshaven", 934, 574, 114_000, Civis: 0, Militares: 0, Estaleiros: 3, Empresa: ""),
            new("FAL", "Fallersleben (KdF-Wagen)", 970, 549, 3_000, Civis: 1, Militares: 1, Estaleiros: 0, Empresa: "Volkswagen"),
            new("SZG", "Salzgitter", 965, 543, 45_000, Civis: 1, Militares: 1, Estaleiros: 0, Empresa: "Reichswerke Hermann Göring"),
        }),
        new("WES", "Vestfália", 5_200_000, ApoioNsdap: 52, new CityData[]
        {
            new("DOR", "Dortmund", 924, 529, 542_000, Civis: 3, Militares: 4, Estaleiros: 0, Empresa: "Aços de Dortmund"),
        }),
        new("RHE", "Renânia", 8_000_000, ApoioNsdap: 50, new CityData[]
        {
            new("ESS", "Essen", 918, 528, 667_000, Civis: 2, Militares: 6, Estaleiros: 0, Empresa: "Krupp"),
            new("COL", "Colônia", 917, 517, 772_000, Civis: 4, Militares: 1, Estaleiros: 0, Empresa: "Ford-Werke"),
            new("DUS", "Düsseldorf", 915, 523, 541_000, Civis: 3, Militares: 3, Estaleiros: 0, Empresa: "Rheinmetall-Borsig"),
            new("DUI", "Duisburg", 915, 528, 435_000, Civis: 2, Militares: 3, Estaleiros: 0, Empresa: "Siderurgia de Duisburg"),
        }),
        new("HES", "Hessen", 3_500_000, ApoioNsdap: 60, new CityData[]
        {
            new("FRA", "Frankfurt", 941, 498, 553_000, Civis: 4, Militares: 1, Estaleiros: 0, Empresa: "Adlerwerke"),
            new("KAS", "Kassel", 952, 524, 216_000, Civis: 1, Militares: 3, Estaleiros: 0, Empresa: "Henschel"),
        }),
        new("THU", "Turíngia", 1_700_000, ApoioNsdap: 62, new CityData[]
        {
            new("ERF", "Erfurt", 974, 517, 166_000, Civis: 2, Militares: 1, Estaleiros: 0, Empresa: "Erma Werke"),
            new("JEN", "Jena", 982, 516, 70_000, Civis: 1, Militares: 1, Estaleiros: 0, Empresa: "Zeiss"),
        }),
        new("SAC", "Saxônia", 5_200_000, ApoioNsdap: 55, new CityData[]
        {
            new("LEI", "Leipzig", 992, 525, 707_000, Civis: 4, Militares: 2, Estaleiros: 0, Empresa: "HASAG"),
            new("DRE", "Dresden", 1012, 520, 630_000, Civis: 4, Militares: 1, Estaleiros: 0, Empresa: "Indústria bélica de Dresden"),
            new("CHE", "Chemnitz", 1001, 514, 337_000, Civis: 3, Militares: 1, Estaleiros: 0, Empresa: "Auto Union"),
        }),
        new("BAY", "Baviera", 8_200_000, ApoioNsdap: 60, new CityData[]
        {
            new("MUN", "Munique", 983, 454, 829_000, Civis: 5, Militares: 3, Estaleiros: 0, Empresa: "BMW"),
            new("NUR", "Nuremberg", 975, 483, 423_000, Civis: 2, Militares: 2, Estaleiros: 0, Empresa: "MAN"),
            new("AUG", "Augsburg", 973, 459, 186_000, Civis: 1, Militares: 2, Estaleiros: 0, Empresa: "Messerschmitt"),
        }),
        new("WUB", "Württemberg e Baden", 5_400_000, ApoioNsdap: 58, new CityData[]
        {
            new("STU", "Stuttgart", 947, 468, 458_000, Civis: 3, Militares: 3, Estaleiros: 0, Empresa: "Daimler-Benz"),
            new("MAN", "Mannheim", 937, 484, 285_000, Civis: 2, Militares: 1, Estaleiros: 0, Empresa: "Lanz"),
        }),
        new("WMK", "Sarre e Palatinado", 1_900_000, ApoioNsdap: 58, new CityData[]
        {
            new("SAA", "Saarbrücken", 916, 479, 133_000, Civis: 2, Militares: 1, Estaleiros: 0, Empresa: "Aços do Sarre"),
            new("LUD", "Ludwigshafen", 937, 483, 144_000, Civis: 2, Militares: 1, Estaleiros: 0, Empresa: "IG Farben BASF"),
        }),
        new("MEC", "Mecklemburgo", 900_000, ApoioNsdap: 63, new CityData[]
        {
            new("ROS", "Rostock", 987, 586, 122_000, Civis: 1, Militares: 1, Estaleiros: 1, Empresa: "Heinkel"),
        }),
        new("OST", "Áustria (Ostmark)", 6_650_000, ApoioNsdap: 50, new CityData[]
        {
            new("VIE", "Viena", 1054, 459, 1_930_000, Civis: 7, Militares: 2, Estaleiros: 0, Empresa: "Indústria bélica de Viena"),
            new("LIN", "Linz", 1023, 459, 128_000, Civis: 1, Militares: 2, Estaleiros: 0, Empresa: "Reichswerke Hermann Göring"),
            new("STY", "Steyr", 1025, 453, 37_000, Civis: 0, Militares: 2, Estaleiros: 0, Empresa: "Steyr-Werke"),
        }),
        new("SUD", "Sudetos", 2_900_000, ApoioNsdap: 65, new CityData[]
        {
            new("REI", "Reichenberg", 1031, 515, 70_000, Civis: 2, Militares: 1, Estaleiros: 0, Empresa: "Indústria bélica dos Sudetos"),
        }),
        new("DAN", "Danzig", 400_000, ApoioNsdap: 60, new CityData[]
        {
            new("DZG", "Danzig", 1071, 598, 250_000, Civis: 1, Militares: 0, Estaleiros: 2, Empresa: ""),
        }),
        new("PBM", "Protetorado da Boêmia e Morávia", 7_300_000, ApoioNsdap: 5, new CityData[]
        {
            new("PRA", "Praga", 1023, 499, 930_000, Civis: 5, Militares: 3, Estaleiros: 0, Empresa: "ČKD"),
            new("PIL", "Pilsen", 1008, 490, 115_000, Civis: 1, Militares: 4, Estaleiros: 0, Empresa: "Škoda"),
            new("BRN", "Brno", 1055, 482, 280_000, Civis: 2, Militares: 2, Estaleiros: 0, Empresa: "Zbrojovka Brno"),
        }),
    };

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
        Country reich = CriarReich(map);

        Imprimir(reich);

        Directory.CreateDirectory("output");
        ThirdReichTerritory.Ocupar(map, reich);
        MapRenderer.SavePng(map, Path.Combine("output", "contries.png"),
            pixelsPerProvince: 16, showCountries: true, showStates: true);
        MapRenderer.SavePng(map, Path.Combine("output", "biomas.png"), pixelsPerProvince: 16);
        MapRenderer.SavePng(map, Path.Combine("output", "berlim.png"),
            pixelsPerProvince: 16, showRegions: true, area: (906, 492, 200, 120));

        MapRenderer.SavePng(map, Path.Combine("output", "antes.png"),
            pixelsPerProvince: 16, showCountries: true);

        var pomerania = reich.Children.OfType<AdminState>().Single(e => e.Code == "POM");

        for (int x = 1056; x <= 1076; x++)
            for (int y = 562; y <= 582; y++)
                if (map.Get(x, y) is { } province)
                    pomerania.TakeProvince(province);

        MapRenderer.SavePng(map, Path.Combine("output", "depois.png"),
            pixelsPerProvince: 16, showCountries: true);    
    }

    static Country CriarReich(WorldMap map)
    {
        var estados = Regioes.Select(r => CriarEstado(map, r)).ToList();
        var reich = new Country("GER", "Reich Alemão", "GER", subStates: estados);
        reich.Politics.RulingPartyCode = "NSDAP";

        // O protetorado é território ocupado: não é core e tem baixa colaboração.
        estados.Single(e => e.Code == Protetorado).TransferOwnership("GER", isCore: false);

        return reich;
    }

    static AdminState CriarEstado(WorldMap map, RegionData dados)
    {
        var cidades = dados.Cidades.Select(c => CriarCidade(map, c)).ToList();
        long interior = dados.Populacao - dados.Cidades.Sum(c => c.Populacao);

        var estado = new AdminState(dados.Code, dados.Name, "GER",
            cities: cidades, basePopulation: interior, baseInfrastructure: 6.0);

        CriarPolitica(estado, dados);
        return estado;
    }

    static City CriarCidade(WorldMap map, CityData dados)
    {
        var cidade = new City(dados.Code, dados.Name, "GER",
            new[] { ProvinciaLivre(map, dados.X, dados.Y) },
            basePopulation: dados.Populacao, baseInfrastructure: 8.0);

        AdicionarFabricas(cidade, $"Indústria civil de {dados.Name}", FactoryType.Civil, dados.Civis);
        AdicionarFabricas(cidade, dados.Empresa, FactoryType.Military, dados.Militares);
        AdicionarFabricas(cidade, $"Estaleiros de {dados.Name}", FactoryType.Dockyard, dados.Estaleiros);

        return cidade;
    }

    // Usa a província indicada ou, se for mar ou já tiver dono, a mais próxima que sirva.
    static Province ProvinciaLivre(WorldMap map, int x, int y, int raioMaximo = 10)
    {
        for (int raio = 0; raio <= raioMaximo; raio++)
        {
            var candidata = (from dx in Enumerable.Range(-raio, 2 * raio + 1)
                             from dy in Enumerable.Range(-raio, 2 * raio + 1)
                             let p = map.Get(x + dx, y + dy)
                             where p is not null && p.IsLand && p.Owner is null
                             orderby dx * dx + dy * dy
                             select p).FirstOrDefault();

            if (candidata is not null) return candidata;
        }

        throw new InvalidOperationException($"Não há província de terra livre perto de ({x}, {y}).");
    }

    static void AdicionarFabricas(City cidade, string grupo, FactoryType tipo, int quantidade)
    {
        if (quantidade == 0) return;

        var fabricas = new FactoryGroup(grupo);
        for (int i = 1; i <= quantidade; i++)
            fabricas.Attach(new Factory($"{grupo} {i}", tipo));

        cidade.AddIndustry(fabricas);
    }

    // Cada região precisa das próprias instâncias de partidos e facções.
    static void CriarPolitica(AdminState estado, RegionData dados)
    {
        double apoio = dados.ApoioNsdap;

        var nsdap = new Party("NSDAP", "Partido Nacional-Socialista",
            new Faction("Núcleo de Hitler", new Leader("Adolf Hitler"), apoio * 0.70));
        nsdap.AddFaction(new Faction("SS", new Leader("Heinrich Himmler"), apoio * 0.15));
        nsdap.AddFaction(new Faction("Plano Quadrienal", new Leader("Hermann Göring"), apoio * 0.15));
        estado.Politics.AddParty(nsdap);

        if (dados.Code == Protetorado)
        {
            estado.Politics.AddParty(new Party("KSC", "Partido Comunista (clandestino)",
                new Faction("Direção no exílio", new Leader("Klement Gottwald"), 30)));
            estado.Politics.AddParty(new Party("RES", "Resistência nacional (clandestina)",
                new Faction("Círculo de Beneš", new Leader("Edvard Beneš"), 65)));
            return;
        }

        // Oposição proibida desde 1933: atua na clandestinidade ou no exílio.
        double oposicao = 100 - apoio;
        estado.Politics.AddParty(new Party("SPD", "Social-Democratas (exílio)",
            new Faction("Sopade", new Leader("Otto Wels"), oposicao * 0.6)));
        estado.Politics.AddParty(new Party("KPD", "Comunistas (clandestinos)",
            new Faction("Direção no exílio", new Leader("Wilhelm Pieck"), oposicao * 0.4)));
    }

    static void Imprimir(Country reich)
    {
        Console.WriteLine("=== 1º de setembro de 1939 ===");
        Console.WriteLine(reich);
        Console.WriteLine($"Apoio ao NSDAP: {reich.Politics.SupportOf("NSDAP"):P0}");
        Console.WriteLine();

        foreach (var estado in reich.Children.OfType<AdminState>())
        {
            Console.WriteLine(estado);
            Console.WriteLine($"    NSDAP: {estado.Politics.SupportOf("NSDAP"):P0}" +
                              $" | Partido dominante: {estado.Politics.DominantParty?.Code}" +
                              (estado.IsCore ? "" : " | ocupado"));

            foreach (var cidade in estado.Children.OfType<City>())
                Console.WriteLine($"    - {cidade}");
        }
    }
}