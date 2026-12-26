using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Models.States.Cities;
using LiesAtWar.Models.States.Contries;

namespace LiesAtWar.Scenarios.PreWar.ThirdReich.ThirdReichTerritories;

// Fronteiras aproximadas de 1º de setembro de 1939, desenhadas à mão (lon, lat).
public static class ThirdReichTerritory
{
    static readonly (double Lon, double Lat)[] Protetorado =
    {
        (12.5, 49.6), (13.0, 49.3), (13.9, 48.9), (14.7, 48.9), (16.0, 48.9), (17.2, 48.85), (18.3, 49.3), (18.5, 49.9), (17.5, 49.7), (16.5, 49.9), (15.8, 50.3), (14.6, 50.5), (13.7, 50.3), (13.0, 49.9)
    };

    static readonly (double Lon, double Lat)[] Alemanha =
    {
        (8.6, 54.9), (9.9, 54.8), (11.0, 54.4), (12.5, 54.5), (14.2, 54.0), (16.0, 54.35), (17.9, 54.8), (17.4, 54.3), (17.0, 53.6), (16.2, 52.9), (15.9, 52.3), (16.1, 51.9), (17.0, 51.6), (17.9, 51.3), (18.4, 50.9), (19.0, 50.5), (18.6, 49.9), (17.2, 48.85), (17.0, 48.6), (17.1, 48.1), (16.4, 47.4), (16.1, 46.85), (15.0, 46.6), (13.7, 46.5), (12.4, 46.7), (12.1, 47.0), (11.0, 46.8), (10.4, 46.9), (9.6, 47.05), (9.6, 47.5), (8.6, 47.8), (7.6, 47.6), (7.6, 48.1), (8.2, 49.0), (6.7, 49.2), (6.4, 49.5), (6.1, 50.1), (6.4, 50.3), (6.0, 50.8), (6.2, 51.4), (5.95, 51.8), (6.8, 51.95), (7.05, 52.4), (6.7, 52.65), (7.2, 53.25), (7.0, 53.35), (8.0, 53.7), (8.6, 53.9), (8.9, 54.0)
    };

    static readonly (double Lon, double Lat)[] PrussiaOriental =
    {
        (19.3, 54.4), (19.9, 54.6), (20.0, 54.95), (21.0, 55.35), (21.1, 55.85), (21.5, 55.5), (22.0, 55.05), (22.8, 54.8), (22.8, 54.4), (22.2, 53.5), (20.5, 53.1), (19.5, 53.3), (19.0, 53.7), (18.9, 54.0), (19.3, 54.2)
    };

    static readonly (double Lon, double Lat)[] Danzig =
    {
        (18.5, 54.45), (18.95, 54.4), (19.2, 54.35), (19.0, 54.1), (18.6, 54.1)
    };

    public static void Ocupar(WorldMap map, Country reich)
    {
        var estados = reich.Children.OfType<AdminState>().ToList();
        string[] separados = { "PBM", "OPR", "DAN" };

        // O protetorado vem primeiro: o contorno da Alemanha o envolve em parte.
        Preencher(map, Protetorado, estados.Where(e => e.Code == "PBM"));
        Preencher(map, PrussiaOriental, estados.Where(e => e.Code == "OPR"));
        Preencher(map, Danzig, estados.Where(e => e.Code == "DAN"));
        Preencher(map, Alemanha, estados.Where(e => !separados.Contains(e.Code)));
    }

    // Cada província livre dentro do contorno vai para a região da cidade mais próxima.
    private static void Preencher(WorldMap map, (double Lon, double Lat)[] contorno,
        IEnumerable<AdminState> estados)
    {
        var sedes = (from estado in estados
                     from cidade in estado.Children.OfType<City>()
                     from p in cidade.Provinces
                     select (Estado: estado, p.X, p.Y)).ToList();
        if (sedes.Count == 0) return;

        var pontos = contorno.Select(c => MapGenerator.Project(c.Lon, c.Lat)).ToArray();

        for (int x = (int)pontos.Min(p => p.X); x <= (int)pontos.Max(p => p.X); x++)
            for (int y = (int)pontos.Min(p => p.Y); y <= (int)pontos.Max(p => p.Y); y++)
            {
                var province = map.Get(x, y);
                if (province is null || !province.IsLand || province.Owner is not null) continue;
                if (!Dentro(pontos, x + 0.5, y + 0.5)) continue;

                var sede = sedes.MinBy(s => (s.X - x) * (s.X - x) + (s.Y - y) * (s.Y - y));
                sede.Estado.AddProvince(province);
            }
    }

    private static bool Dentro((double X, double Y)[] contorno, double x, double y)
    {
        bool dentro = false;

        for (int i = 0, j = contorno.Length - 1; i < contorno.Length; j = i++)
        {
            var a = contorno[i];
            var b = contorno[j];
            if ((a.Y > y) != (b.Y > y) && x < (b.X - a.X) * (y - a.Y) / (b.Y - a.Y) + a.X)
                dentro = !dentro;
        }

        return dentro;
    }
}