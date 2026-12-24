using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.Biomes;
using LiesAtWar.Rendering.PngWriters;

namespace LiesAtWar.Rendering.MapRenderers;

public static class MapRenderer
{

    public static void SavePng(
        WorldMap map,
        string path,
        int targetWidth = 1920,
        int targetHeight = 1080,
        bool showRegions = false,
        bool keepAspectRatio = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(targetWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(targetHeight);

        var pixels = new byte[targetWidth * targetHeight * 3];
        var seaColor = ColorOf(Biome.Sea);

        // Fundo padrão (mar)
        for (int i = 0; i < pixels.Length; i += 3)
        {
            pixels[i] = seaColor.R;
            pixels[i + 1] = seaColor.G;
            pixels[i + 2] = seaColor.B;
        }

        double scaleX = (double)targetWidth / map.Width;
        double scaleY = (double)targetHeight / map.Height;
        double drawWidth = targetWidth;
        double drawHeight = targetHeight;
        double offsetX = 0;
        double offsetY = 0;

        if (keepAspectRatio)
        {
            double scale = Math.Min(scaleX, scaleY);
            drawWidth = map.Width * scale;
            drawHeight = map.Height * scale;
            offsetX = (targetWidth - drawWidth) / 2.0;
            offsetY = (targetHeight - drawHeight) / 2.0;
        }

        for (int py = 0; py < targetHeight; py++)
        {
            if (py < offsetY || py >= offsetY + drawHeight) continue;

            double ny = (py - offsetY) / drawHeight; // 0..1 (topo -> base)
            int mapY = Math.Clamp((int)((1.0 - ny) * map.Height), 0, map.Height - 1);

            for (int px = 0; px < targetWidth; px++)
            {
                if (px < offsetX || px >= offsetX + drawWidth) continue;

                double nx = (px - offsetX) / drawWidth; // 0..1
                int mapX = Math.Clamp((int)(nx * map.Width), 0, map.Width - 1);

                var province = map.Get(mapX, mapY);
                if (province is null) continue;

                var color = ColorOf(province.Biome);

                if (showRegions && province.IsLand)
                {
                    var west = map.Get(mapX - 1, mapY);
                    var north = map.Get(mapX, mapY + 1);

                    // Detecta borda na transição de pixel entre províncias vizinhas
                    int prevMapX = (int)Math.Clamp(((px - 1 - offsetX) / drawWidth) * map.Width, 0, map.Width - 1);
                    int prevMapY = (int)Math.Clamp((1.0 - ((py - 1 - offsetY) / drawHeight)) * map.Height, 0, map.Height - 1);

                    var leftNeighbor = map.Get(prevMapX, mapY);
                    var topNeighbor = map.Get(mapX, prevMapY);

                    bool isBorder = (px > offsetX && IsBorder(province, leftNeighbor)) ||
                                    (py > offsetY && IsBorder(province, topNeighbor));

                    if (isBorder)
                        color = (40, 40, 40);
                }

                int idx = (py * targetWidth + px) * 3;
                pixels[idx] = color.R;
                pixels[idx + 1] = color.G;
                pixels[idx + 2] = color.B;
            }
        }

        PngWriter.Save(path, targetWidth, targetHeight, pixels);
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
