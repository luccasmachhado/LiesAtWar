using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.Biomes;
using LiesAtWar.Models.States;
using LiesAtWar.Models.States.AdminStates;
using LiesAtWar.Rendering.PngWriters;

namespace LiesAtWar.Rendering.MapRenderers;

public static class MapRenderer
{

    // Cada província vira um bloco de pixelsPerProvince x pixelsPerProvince.
    // A imagem cresce junto, então o enquadramento da Europa não muda.
    // "area" (em províncias, origem no canto sudoeste) gera só um recorte.
    public static void SavePng(
        WorldMap map,
        string path,
        int pixelsPerProvince = 16,
        bool showRegions = false,
        (int X, int Y, int Width, int Height)? area = null,
        bool showCountries = false,
        bool showStates = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pixelsPerProvince);

        var (x0, y0, columns, rows) = area ?? (0, 0, map.Width, map.Height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);

        int width = checked(columns * pixelsPerProvince);
        int height = checked(rows * pixelsPerProvince);
        var pixels = new byte[checked(width * height * 3)];
        int border = Math.Max(1, pixelsPerProvince / 16); // espessura da linha de região
        int stateLine = Math.Max(1, pixelsPerProvince / 4);
        int countryLine = Math.Max(1, pixelsPerProvince / 2);

        for (int row = 0; row < rows; row++)
        {
            int mapY = y0 + rows - 1 - row; // o norte fica no topo da imagem

            for (int column = 0; column < columns; column++)
            {
                int mapX = x0 + column;
                var province = map.Get(mapX, mapY);
                var color = showCountries && province is { IsLand: true }
                    ? CountryColor(province)
                    : ColorOf(province?.Biome ?? Biome.Sea);

                var west = map.Get(mapX - 1, mapY);
                var north = map.Get(mapX, mapY + 1);

                // Espessura da linha a oeste e ao norte; 0 quando não há fronteira.
                int westLine = 0, northLine = 0;
                var westColor = ((byte)40, (byte)40, (byte)40);
                var northColor = westColor;

                if (province is not null)
                {
                    (westLine, westColor) = LineFor(province, west);
                    (northLine, northColor) = LineFor(province, north);
                }

                for (int dy = 0; dy < pixelsPerProvince; dy++)
                {
                    for (int dx = 0; dx < pixelsPerProvince; dx++)
                    {
                        var (r, g, b) = dx < westLine ? westColor
                            : dy < northLine ? northColor
                            : color;

                        int idx = ((row * pixelsPerProvince + dy) * width
                                   + column * pixelsPerProvince + dx) * 3;
                        pixels[idx] = r;
                        pixels[idx + 1] = g;
                        pixels[idx + 2] = b;
                    }
                }
            }
        }

        PngWriter.Save(path, width, height, pixels);

        // País tem prioridade sobre estado, e estado sobre a grade de regiões.
        (int, (byte, byte, byte)) LineFor(Province province, Province? other)
        {
            if (showCountries && IsCountryBorder(province, other))
                return (countryLine, ((byte)20, (byte)20, (byte)20));
            if (showStates && IsStateBorder(province, other))
                return (stateLine, ((byte)235, (byte)235, (byte)225));
            if (showRegions && IsBorder(province, other))
                return (border, ((byte)40, (byte)40, (byte)40));
            return (0, default);
        }
    }

    private static bool IsBorder(Province province, Province? other) =>
        other is not null && province.IsLand && other.IsLand && province.RegionId != other.RegionId;

    // Sobe a hierarquia (cidade -> estado -> país) até a raiz.
    private static State? CountryOf(Province province)
    {
        State? state = province.Owner;
        while (state?.Parent is not null) state = state.Parent;
        return state;
    }

    private static bool IsCountryBorder(Province province, Province? other) =>
        other is not null && province.IsLand && other.IsLand
        && CountryOf(province)?.OwnerTag != CountryOf(other)?.OwnerTag;

    // O AdminState da província, direto ou passando pela cidade.
    private static AdminState? AdminStateOf(Province province)
    {
        State? state = province.Owner;
        while (state is not null and not AdminState) state = state.Parent;
        return state as AdminState;
    }

    private static bool IsStateBorder(Province province, Province? other) =>
        other is not null && province.IsLand && other.IsLand
        && AdminStateOf(province) != AdminStateOf(other);

    private static (byte R, byte G, byte B) CountryColor(Province province)
    {
        var country = CountryOf(province);
        if (country is null) return (190, 190, 180); // sem dono

        var color = country.OwnerTag switch
        {
            "GER" => ((byte)90, (byte)100, (byte)105),
            "LUX" => ((byte)120, (byte)190, (byte)210),
            "BEL" => ((byte)210, (byte)170, (byte)40),
            "NLD" => ((byte)230, (byte)130, (byte)40),
            "CHE" => ((byte)200, (byte)60, (byte)60),
            "DNK" => ((byte)190, (byte)80, (byte)110),
            "SVK" => ((byte)150, (byte)120, (byte)200),
            "EST" => ((byte)80, (byte)150, (byte)220),
            "LVA" => ((byte)140, (byte)50, (byte)70),
            "LTU" => ((byte)120, (byte)140, (byte)50),
            "IRL" => ((byte)50, (byte)160, (byte)90),
            "PRT" => ((byte)40, (byte)120, (byte)60),
            "BGR" => ((byte)90, (byte)110, (byte)60),
            "HUN" => ((byte)70, (byte)150, (byte)110),
            "GRC" => ((byte)60, (byte)130, (byte)230),
            "FIN" => ((byte)220, (byte)220, (byte)240),
            "SWE" => ((byte)40, (byte)90, (byte)170),
            "NOR" => ((byte)110, (byte)60, (byte)140),
            "ROU" => ((byte)220, (byte)200, (byte)60),
            "YUG" => ((byte)60, (byte)80, (byte)150),
            "ESP" => ((byte)200, (byte)110, (byte)30),
            "GBR" => ((byte)180, (byte)40, (byte)90),
            "ITA" => ((byte)60, (byte)140, (byte)70),
            "FRA" => ((byte)70, (byte)100, (byte)200),
            "POL" => ((byte)220, (byte)110, (byte)150),
            "TUR" => ((byte)150, (byte)40, (byte)40),
            "SOV" => ((byte)170, (byte)30, (byte)30),
            "ISL" => ((byte)90, (byte)170, (byte)190),
            _ => ColorFromTag(country.OwnerTag)
        };

        // Território ocupado (não core) aparece mais claro.
        if (province.Owner!.IsCore) return color;

        var (r, g, b) = color;
        return ((byte)((r + 255) / 2), (byte)((g + 255) / 2), (byte)((b + 255) / 2));
    }

    // Mesma tag, mesma cor em todas as execuções (GetHashCode de string muda a cada uma).
    private static (byte R, byte G, byte B) ColorFromTag(string tag)
    {
        uint hash = 2166136261;
        foreach (char c in tag) hash = unchecked((hash ^ c) * 16777619);

        return ((byte)(60 + hash % 160), (byte)(60 + (hash >> 8) % 160), (byte)(60 + (hash >> 16) % 160));
    }

    private static (byte R, byte G, byte B) ColorOf(Biome biome) => biome switch
    {
        Biome.Sea => (64, 105, 150),
        Biome.Flat => (170, 196, 110),
        Biome.Hill => (176, 154, 100),
        Biome.Forest => (62, 120, 70),
        Biome.Urban => (130, 130, 135),
        Biome.Mountain => (120, 100, 88),
        Biome.Desert => (222, 200, 140),
        Biome.Swamp => (100, 130, 105),
        Biome.Jungle => (30, 95, 50),
        _ => throw new ArgumentOutOfRangeException(nameof(biome), biome, "Bioma sem cor")
    };
}