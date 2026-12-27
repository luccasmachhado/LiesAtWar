using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.States;

namespace LiesAtWar.Models.Map.CountryPalettes;

// Escolhe uma cor por país, o mais diferente possível das dos vizinhos (e das demais).
public static class CountryPalette
{
    public static Dictionary<string, (byte R, byte G, byte B)> Build(WorldMap map)
    {
        var neighbors = Neighbors(map);
        var candidates = Candidates();
        var sea = ToLab((64, 105, 150));
        var chosen = new Dictionary<string, (byte R, byte G, byte B)>();
        var labs = new Dictionary<string, (double L, double A, double B)>();

        var fixedColors = new Dictionary<string, (byte R, byte G, byte B)>
        {
            // Europa Ocidental
            ["GER"] = (90, 100, 105),   // Alemanha - cinza-azulado
            ["FRA"] = (70, 105, 155),   // França - azul
            ["ENG"] = (175, 65, 65),     // Reino Unido - vermelho
            ["IRE"] = (75, 130, 80),     // Irlanda - verde
            ["BEL"] = (195, 175, 85),    // Bélgica - amarelo
            ["HOL"] = (205, 135, 65),    // Países Baixos - laranja
            ["LUX"] = (100, 155, 185),   // Luxemburgo - azul-claro
            ["SWI"] = (175, 75, 75),     // Suíça - vermelho

            // Europa Central
            ["AUS"] = (205, 200, 185),   // Áustria - branco acinzentado
            ["POL"] = (195, 145, 155),   // Polônia - rosa antigo
            ["CZE"] = (105, 145, 150),   // Tchecoslováquia - azul-petróleo
            ["HUN"] = (145, 120, 80),    // Hungria - marrom-oliva

            // Europa Setentrional
            ["NOR"] = (90, 115, 145),   // Noruega - azul-acinzentado
            ["SWE"] = (80, 145, 165),    // Suécia - azul-ciano
            ["FIN"] = (155, 175, 190),   // Finlândia - azul-claro
            ["DEN"] = (160, 85, 85),     // Dinamarca - vermelho
            ["ICE"] = (180, 195, 200),   // Islândia - cinza-gelo

            // Europa Meridional
            ["ITA"] = (95, 130, 75),     // Itália - verde militar
            ["SPA"] = (190, 160, 75),    // Espanha - amarelo-ocre
            ["POR"] = (95, 125, 95),     // Portugal - verde
            ["GRE"] = (95, 145, 185),    // Grécia - azul
            ["ALB"] = (145, 55, 60),     // Albânia - vermelho-escuro
            ["YUG"] = (90, 110, 155),    // Iugoslávia - azul

            // Europa Oriental
            ["SOV"] = (170, 30, 30),     // União Soviética - vermelho
            ["ROM"] = (195, 175, 75),    // Romênia - amarelo
            ["BUL"] = (105, 140, 100),   // Bulgária - verde
            ["EST"] = (85, 135, 175),    // Estônia - azul
            ["LAT"] = (135, 65, 80),     // Letônia - vinho
            ["LIT"] = (165, 150, 75),    // Lituânia - mostarda

            // Eurásia
            ["TUR"] = (160, 70, 65),     // Turquia - vermelho-terra
        };

        foreach (var (tag, color) in fixedColors)
        {
            chosen[tag] = color;
            labs[tag] = ToLab(color);
        }

        // Quem tem mais vizinhos escolhe primeiro. A tag desempata, para o resultado não mudar.
        foreach (var tag in neighbors.Keys
                     .OrderByDescending(t => neighbors[t].Count)
                     .ThenBy(t => t, StringComparer.Ordinal))
        {
            var best = candidates.MaxBy(candidate =>
            {
                var lab = ToLab(candidate);
                double score = Distance(lab, sea);

                foreach (var (other, otherLab) in labs)
                {
                    // Vizinho pesa mais: para quem está longe basta metade da diferença.
                    double weight = neighbors[tag].Contains(other) ? 1.0 : 2.0;
                    score = Math.Min(score, Distance(lab, otherLab) * weight);
                }

                return score;
            });

            chosen[tag] = best;
            labs[tag] = ToLab(best);
        }

        return chosen;
    }

    // Tag do país dono da província (sobe cidade -> estado -> país); null se não tiver dono.
    public static string? TagOf(Province? province)
    {
        State? state = province?.Owner;
        while (state?.Parent is not null) state = state.Parent;
        return state?.OwnerTag;
    }

    private static Dictionary<string, HashSet<string>> Neighbors(WorldMap map)
    {
        var result = new Dictionary<string, HashSet<string>>();

        foreach (var province in map.Provinces)
        {
            var tag = TagOf(province);
            if (tag is null) continue;
            if (!result.ContainsKey(tag)) result[tag] = new();

            foreach (var other in new[] { map.Get(province.X + 1, province.Y), map.Get(province.X, province.Y + 1) })
            {
                var otherTag = TagOf(other);
                if (otherTag is null || otherTag == tag) continue;
                if (!result.ContainsKey(otherTag)) result[otherTag] = new();

                result[tag].Add(otherTag);
                result[otherTag].Add(tag);
            }
        }

        return result;
    }

    // Grade de cores RGB, sem as quase pretas nem as quase brancas.
    private static List<(byte R, byte G, byte B)> Candidates()
    {
        byte[] levels = [0, 51, 102, 153, 204, 255];

        return (from r in levels
                from g in levels
                from b in levels
                let lightness = ToLab((r, g, b)).L
                where lightness > 30 && lightness < 92
                select (r, g, b)).ToList();
    }

    private static double Distance((double L, double A, double B) x, (double L, double A, double B) y) =>
        Math.Sqrt(Math.Pow(x.L - y.L, 2) + Math.Pow(x.A - y.A, 2) + Math.Pow(x.B - y.B, 2));

    // CIELAB: a distância entre duas cores se aproxima da diferença que o olho percebe.
    private static (double L, double A, double B) ToLab((byte R, byte G, byte B) color)
    {
        static double Linear(byte v)
        {
            double c = v / 255.0;
            return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        static double F(double t) => t > 0.008856 ? Math.Cbrt(t) : 7.787 * t + 16.0 / 116;

        double r = Linear(color.R), g = Linear(color.G), b = Linear(color.B);
        double x = F((0.4124 * r + 0.3576 * g + 0.1805 * b) / 0.95047);
        double y = F(0.2126 * r + 0.7152 * g + 0.0722 * b);
        double z = F((0.0193 * r + 0.1192 * g + 0.9505 * b) / 1.08883);

        return (116 * y - 16, 500 * (x - y), 200 * (y - z));
    }
}
