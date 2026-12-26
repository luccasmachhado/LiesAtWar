using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.Biomes;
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
        int pixelsPerProvince = 8,
        bool showRegions = false,
        (int X, int Y, int Width, int Height)? area = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pixelsPerProvince);

        var (x0, y0, columns, rows) = area ?? (0, 0, map.Width, map.Height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);

        int width = checked(columns * pixelsPerProvince);
        int height = checked(rows * pixelsPerProvince);
        var pixels = new byte[checked(width * height * 3)];
        int border = Math.Max(1, pixelsPerProvince / 16); // espessura da linha de região

        for (int row = 0; row < rows; row++)
        {
            int mapY = y0 + rows - 1 - row; // o norte fica no topo da imagem

            for (int column = 0; column < columns; column++)
            {
                int mapX = x0 + column;
                var province = map.Get(mapX, mapY);
                var color = ColorOf(province?.Biome ?? Biome.Sea);

                bool westBorder = showRegions && province is not null
                    && IsBorder(province, map.Get(mapX - 1, mapY));
                bool northBorder = showRegions && province is not null
                    && IsBorder(province, map.Get(mapX, mapY + 1));

                for (int dy = 0; dy < pixelsPerProvince; dy++)
                {
                    for (int dx = 0; dx < pixelsPerProvince; dx++)
                    {
                        bool line = (westBorder && dx < border) || (northBorder && dy < border);
                        var (r, g, b) = line ? ((byte)40, (byte)40, (byte)40) : color;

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
    }

    private static bool IsBorder(Province province, Province? other) =>
        other is not null && province.IsLand && other.IsLand && province.RegionId != other.RegionId;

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